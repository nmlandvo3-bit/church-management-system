# Design system

Applies to every screen.

All colours, fonts and sizes are in `Look/Theme.cs`. Screens take them from there instead of choosing their own.

| Use | Colour |
|---|---|
| Menu | Navy `#14233B`, chosen or pointed at `#213555` |
| Page and cards | `#F3F5F8`, white with a `#DDE2E9` border |
| Text | `#1B2638`, less important `#566275` |
| Main button and links | Teal `#00766A` |
| Charts | Income teal `#00897B`, expenses amber `#C28519` |

The two chart colours were checked with a validator: they can be told apart with common kinds of colour blindness and have at least 3:1 contrast on white. A colour never carries meaning alone; there is always a name or legend.

- **Fonts:** Segoe UI 9 to 19 points. **Icons:** Segoe MDL2 Assets. Both come with Windows.
- **Sizes:** written for 100% display scaling and converted with `Theme.Px`.
- **Empty lists** say so in words and, where useful, give the last date.

## Parts

| Class | Purpose |
|---|---|
| `ShellView` | Side menu, bar at the top and dashboard after signing in |
| `SideMenu` | Groups, search, and only the screens the role allows. New screens are added to `MenuGroup.All`. An entry can pass a start value to the screen, such as the tab to open |
| `DashboardView` | Arranges shortcuts, figures and cards to the width of the window |
| `CardsView` | A scrolling page of buttons, figures and cards, fitted to the width |
| `FigureTile`, `FinanceChart`, `BarCard`, `ServicesCard`, `NoticeCard`, `BudgetCard` | The parts of the dashboards |
| `FinancePage`, `FinanceDialog` | Pages and small windows of Finance, built from the same rows, lists and fields |
| `ScreenStyle` | Gives an ordinary screen the colours above: call `ScreenStyle.Apply(this)` after `InitializeComponent`. The form's `AcceptButton` becomes the teal main button |
| `DetailsCard` | Picture, name and a list of details |
| `RecordPrinter` | Prints a list, or one record with its photo |
| `FlatButton`, `Card`, `PhotoPanel` | Basic parts |

`DashboardStore` in the Core project reads the figures, and reads only the areas the person may see.

## How the figures are made

- **Income, expenses, balance:** for the year chosen in the chart. It opens on the newest year with records. Balance is income minus expenses of that year only.
- **Joined this year:** from the year of the joining date.
- **Assets available / on loan:** the quantities in stock and still out, all categories together.
- **Preschool admissions and classes:** two separate lists in the database, so the numbers can differ.
