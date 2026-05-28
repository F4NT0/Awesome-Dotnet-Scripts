#:package Spectre.Console@0.49.1

using Spectre.Console;

// Intro
var intro = new Panel("NEOVIM CHEATSHEET CLI")
  .Border(BoxBorder.Rounded)
  .BorderColor(Color.Grey);

AnsiConsole.Write(intro);

// Option List
var selection = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
      .Title("[green]Select the Neovim plugin:[/]")
      .PageSize(10)
      .MoreChoicesText("[grey]Scroll for more options[/]")
      .AddChoices(
        new[] {
          "Tabs",
          "Window Management"
        }
      )
    );
switch (selection)
{
  case "Tabs":
    ShowTabsPanel();
    break;
  case "Window Management":
    ShowWinMgtPanel();
    break;
}

// Window Management

void ShowWinMgtPanel()
{

  AnsiConsole.Clear();

  var win_mgt = new Table();
  win_mgt.Border(TableBorder.Rounded);
  win_mgt.ShowRowSeparators();
  win_mgt.AddColumn("[bold]Command[/]");
  win_mgt.AddColumn("[bold]Description[/]");
  win_mgt.AddRow("[green]Ctrl + H/J/K/L[/]", "Navigate windows.");
  win_mgt.AddRow("[green]Ctrl + -> <-[/]", "Resize window left or right");
  win_mgt.AddRow("[green]Ctrl + Up/Down[/]", "Resize window up or down");

  var panel_win_mgt = new Panel(win_mgt)
    .Header("Window Management")
    .Border(BoxBorder.Rounded)
    .BorderColor(Color.Grey);

  AnsiConsole.Write(panel_win_mgt);
}

// Buffer Tabs

void ShowTabsPanel()
{
  AnsiConsole.Clear();

  var tabs = new Table();
  tabs.Border(TableBorder.Rounded);
  tabs.ShowRowSeparators();
  tabs.AddColumn("[bold]Command[/]");
  tabs.AddColumn("[bold]Description[/]");
  tabs.AddRow("[green]Alt + ,/.[/]", "Previous/Next tab");
  tabs.AddRow("[green]Alt + <- ->[/]", "Move tab left/right");
  tabs.AddRow("[green]Alt +  1-6[/]", "Jump to tab 1-6");
  tabs.AddRow("[green]Alt +  P[/]", "Pin current tab");
  tabs.AddRow("[green]Alt +  C[/]", "Close current tab");


  var panel_tabs = new Panel(tabs)
    .Header("Tabs management")
    .Border(BoxBorder.Rounded)
    .BorderColor(Color.Grey);

  AnsiConsole.Write(panel_tabs);
}










