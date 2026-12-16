// <copyright file="GeneralLedgerTestDatabase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Repositories;
using FatturaFacile.Infrastructure.Repositories;
using FatturaFacile.Infrastructure.Security;
using FatturaFacile.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace FatturaFacile.UnitTests;

/// <summary>
/// An in-memory SQLite database with the real model, the tenant interceptor (and its ledger guard) and a small chart of accounts,
/// for the General Ledger handler and guard tests.
/// </summary>
internal sealed class GeneralLedgerTestDatabase : IDisposable
{
    private readonly SqliteConnection connection = new("DataSource=:memory:");
    private readonly ServiceProvider provider;

    /// <summary>
    /// Initializes a new instance of the <see cref="GeneralLedgerTestDatabase"/> class.
    /// </summary>
    /// <param name="withTriggers">Whether the SQLite guard triggers of the migration are installed.</param>
    public GeneralLedgerTestDatabase(bool withTriggers = false)
    {
        connection.Open();
        var options = new DbContextOptionsBuilder<FatturaFacileDbContext>()
            .UseSqlite(connection)
            .AddInterceptors(new TenantSaveChangesInterceptor(Tenant))
            .Options;
        Context = new FatturaFacileDbContext(options, Tenant, new AesGcmFieldEncryptor(new byte[32]));
        _ = Context.Database.EnsureCreated();

        if (withTriggers)
        {
            foreach (var statement in LedgerGuardSql.Create)
            {
                _ = Context.Database.ExecuteSqlRaw(statement);
            }
        }

        UnitOfWork = new UnitOfWork(Context);
        DomainUnitOfWork = new ContextDomainUnitOfWork(Context);

        ServiceCollection services = new();
        _ = services.AddLogging();
        _ = services.AddSingleton(Context);
        _ = services.AddSingleton(DomainUnitOfWork);
        _ = services.AddSingleton(Mock.Of<ICurrentUserService>());
        _ = services.AddSingleton(Mock.Of<IDateTimeProvider>(static d => d.UtcNow == DateTime.UtcNow));
        _ = services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        _ = services.AddApplicationServices();
        provider = services.BuildServiceProvider();
        Journal = provider.GetRequiredService<DesktopJournal>();
        LedgerAccounts = provider.GetRequiredService<IRepository<LedgerAccount>>();

        Cash = AddAccount("1000", "Cash", "asset", "debit");
        Revenue = AddAccount("3000", "Revenue", "revenue", "credit");
        Expense = AddAccount("4000", "Expense", "expense", "debit");
        _ = Context.SaveChanges();
    }

    /// <summary>
    /// Gets the active tenant service.
    /// </summary>
    public CurrentTenantService Tenant { get; } = new();

    /// <summary>
    /// Gets the database context.
    /// </summary>
    public FatturaFacileDbContext Context { get; }

    /// <summary>
    /// Gets the unit of work over the context.
    /// </summary>
    public UnitOfWork UnitOfWork { get; }

    /// <summary>
    /// Gets the domain unit of work over the context.
    /// </summary>
    public FatturaFacile.Domain.Repositories.IUnitOfWork DomainUnitOfWork { get; }

    /// <summary>
    /// Gets the desktop journal facade.
    /// </summary>
    public DesktopJournal Journal { get; }

    /// <summary>
    /// Gets the ledger account repository.
    /// </summary>
    public FatturaFacile.Domain.Repositories.IRepository<LedgerAccount> LedgerAccounts { get; }

    /// <summary>
    /// Gets the cash account (debit normal).
    /// </summary>
    public ChartOfAccount Cash { get; }

    /// <summary>
    /// Gets the revenue account (credit normal).
    /// </summary>
    public ChartOfAccount Revenue { get; }

    /// <summary>
    /// Gets the expense account (debit normal).
    /// </summary>
    public ChartOfAccount Expense { get; }

    /// <inheritdoc/>
    public void Dispose()
    {
        UnitOfWork.Dispose();
        Context.Dispose();
        provider.Dispose();
        connection.Dispose();
    }

    private ChartOfAccount AddAccount(string code, string name, string type, string normal)
    {
        LedgerAccount ledgerAccount = new(code, name, type, normal);
        _ = Context.Set<LedgerAccount>().Add(ledgerAccount);
        ChartOfAccount account = new()
        {
            Id = ledgerAccount.Id,
            TenantId = Tenant.TenantId,
            Code = code,
            AccountCode = code,
            Name = name,
            Type = type,
            AccountType = type,
            NormalBalance = normal,
        };
        _ = Context.Set<ChartOfAccount>().Add(account);
        return account;
    }

    private sealed class ContextDomainUnitOfWork(FatturaFacileDbContext context) : IUnitOfWork
    {
        public bool HasActiveTransaction => context.Database.CurrentTransaction is not null;

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            context.SaveChangesAsync(cancellationToken);

        public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            // Ownership of the EF transaction is transferred to EfUnitOfWorkTransaction.
#pragma warning disable IDISP001
            var transaction = await context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
#pragma warning restore IDISP001
            return new EfUnitOfWorkTransaction(transaction);
        }

        public void DiscardChanges() => context.ChangeTracker.Clear();
    }
}
