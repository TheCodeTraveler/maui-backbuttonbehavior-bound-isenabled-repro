# BackButtonBehavior.IsEnabled is ignored when Command is bound too

`BackButtonBehavior.IsEnabled` set in XAML, as a value or a binding, is ignored when `Command` is bound too.

```shell
dotnet run -c Release -- bug
```

It needs only the .NET SDK 11.0.100 or later (no workload or device). The package is Microsoft.Maui.Controls 11.0.20.

| Case | What it does | Expected from the run |
|---|---|---|
| `bug` | Binds `Command`, and sets `IsEnabled` to `False` with a binding ([BoundPage.xaml](BoundPage.xaml)) and a value ([LiteralPage.xaml](LiteralPage.xaml)) | `IsEnabled` is `True` |
| `control` | Binds `IsEnabled` without a `Command`, and both on a `Button` ([ControlPage.xaml](ControlPage.xaml)) | `IsEnabled` is `False` |
| `fix` | Workaround: puts the state in `CanExecute` ([CanExecutePage.xaml](CanExecutePage.xaml)) | `IsEnabled` is `False` |

A case exits with code 0 when it behaves as the table says, so CI is green only when the bug shows and the other cases are clean.

To try another version: `dotnet run -c Release -p:MauiVersion=<version> -- bug`

- Issue: https://github.com/dotnet/maui/issues/42449
- CI run: https://github.com/TheCodeTraveler/maui-backbuttonbehavior-bound-isenabled-repro/actions/runs/51824930783

Drafted by Brandon's Claude (AI) on Brandon's behalf.
