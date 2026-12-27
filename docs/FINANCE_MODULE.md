# Finance module

![Finance dashboard with made-up data](pictures/finance.png)

## What it does

| Page | Contents |
|---|---|
| Dashboard | Income, expenses, surplus and money in all accounts for a financial year, compared with a year earlier; months; categories; accounts; budgets; what needs attention |
| Transactions | Income, expenses and transfers in one list, with ten filters; receipts and vouchers; correct, void, approve and reject |
| Budgets | A yearly amount for each category, the expected and actual amount, and copying from another year with a percentage |
| Recurring items | Weekly, monthly, quarterly and yearly items, recorded with one click when due |
| Accounts | Cash, bank and mobile money accounts with balances; transfers; reconciliation with a statement or cash count |
| Reports | Income and expenditure with a year earlier, every month of a year, cash and bank, budget and actual, giving by person, list of transactions; printing, PDF and Excel |
| Setup | Categories, payment methods, financial years, closing months, approval limit, and the church name on receipts |

## Rules of the books

The database enforces rules 1 to 8 itself, in the trigger `TR_FinanceTransactions_Rules` and related ones.

1. Income gets a receipt number (R), an expense a voucher number (V), a transfer a T number. Numbers have no gaps.
2. A saved record never changes and is never deleted. **Void** takes it out of the totals, with a reason. **Correct** voids it and saves a new, linked record in one step.
3. A transfer moves money between accounts. It is neither income nor expense.
4. Only posted records count in totals, balances and reports.
5. With an approval limit, an expense of that amount or more waits until someone else who manages the finances approves it. Nobody approves their own entry. The limit is off at first.
6. In a closed month nothing can be added, approved, corrected or voided.
7. A record on a completed reconciliation cannot be voided until the reconciliation is undone.
8. A date must lie in a financial year, and not before the opening date of the account.
9. A reconciliation can only be finished when the ticked records add up to the statement exactly.
10. "Expected so far" is the yearly budget divided by twelve, times the months that have started.

## Who may do what

| Role | Finance |
|---|---|
| System Administrator | Everything, including approve, void, correct, close months and settings |
| Finance Officer | Add records, budgets, recurring items, accounts, categories and reconciliations. May withdraw nothing that is posted |
| Church Administrator | See and export everything, change nothing |
| Others | No access |

Consequence: approval needs two System Administrators if one of them enters expenses. Letting the Church Administrator approve is a decision for the church.

Names of members are offered as givers only to people who may see members. Others type the name.

## Database (migration 010)

`IncomeTbl`, `ExpenseTbl` and `Category` are replaced.

| New | Purpose |
|---|---|
| `FinanceTransactions` | The ledger: one row for each income, expense or transfer |
| `FinanceAccounts`, `PaymentMethods`, `FinanceCategories` | What a record refers to |
| `FinanceYears`, `FinancePeriods` | Financial years and their months, open or closed |
| `FinanceBudgets`, `FinanceRecurring` | Plans |
| `FinanceReconciliations`, `FinanceReconciledItems` | Completed statements and the records on them |
| `FinanceSettings` | Approval limit and the text on receipts |
| `FinanceLedger` (view) | What each posted record does to an account |

Amounts are `decimal(18,2)`. Foreign keys link all of them. There is deliberately no foreign key to `NewMembers`: removing a member must not change the books, so the name is also kept as text. No table outside finance changes. All tables are in the audit log.

### What happens to existing records

- Every record keeps its name, amount, category, date and old number (`OldRecordID`). The update compares every value and cancels itself on any difference.
- The old records do not say where the money was kept. They go to one account, "Main account", with opening balance 0. Correct its name, type and opening balance under Accounts after the update.
- Their payment method is "Not recorded".
- A category used for both income and expenses, or for neither, becomes one of each kind.
- Categories with "tithe", "offering" or "donation" in the name count as such in the giving report. Check them under Setup.
- A financial year from January to December is made for each year with records.

### Undo

`Update-ChurchDatabase.ps1 -Undo -UndoTo 9` puts posted records back in the old tables, including new ones. Accounts, givers, budgets, reconciliations and voided records do not fit there and remain only in the backup made at the start. Undo refuses while transfers or pending records exist, or when a text is too long for the old columns.

## Code

- `ChurchManagementSystem.Core`: `FinanceStore` (saving and lists), `FinanceReports` (dashboard and statements), `XlsxWriter`, `AmountInWords`. All SQL has parameters.
- `ChurchFinances`: `FinanceForm` and `ReconcileForm` open in the Visual Studio designer. The pages and `FinanceDialog` are built in code from shared parts.
- PDF files use iTextSharp 5, which has the AGPL licence.

## Try it with made-up records

Choose the example records in the first-time setup. `example_finance.sql` adds two years of made-up finances.

## Not included

- Links to a bank or payment service, and importing statements.
- Double-entry bookkeeping with a full chart of accounts, loans, or depreciation.
- Sending receipts by email.
