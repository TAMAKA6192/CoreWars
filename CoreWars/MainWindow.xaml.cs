namespace CoreWars;

using System.Windows;
using System.Windows.Threading;

using CoreWars.Core;
using CoreWars.Resources;

public partial class MainWindow : Window {
    private Mars? _mars;
    private DispatcherTimer? _timer;
    private bool _battleRunning;
    private const int MemorySize = 8000;

    public MainWindow() {
        InitializeComponent();
        InitializeLocalization();
        InitializeTimer();
        SpeedSlider.ValueChanged += SpeedSlider_ValueChanged;
    }

    private void InitializeLocalization() {
        Title = LocalizedStrings.WindowTitle;
        StartButton.Content = LocalizedStrings.StartBattle;
        StopButton.Content = LocalizedStrings.Stop;
        ResetButton.Content = LocalizedStrings.Reset;
        SpeedLabelText.Content = LocalizedStrings.Speed;
        BattleStatusText.Text = LocalizedStrings.BattleStatus;
        CycleLabel.Text = LocalizedStrings.Cycle;
        AliveCountLabel.Text = LocalizedStrings.WarriorsAlive;
        WarriorsText.Text = LocalizedStrings.Warriors;
        Warrior1Text.Text = LocalizedStrings.Warrior1;
        Warrior2Text.Text = LocalizedStrings.Warrior2;
        Warrior1Status.Text = LocalizedStrings.StatusReady;
        Warrior2Status.Text = LocalizedStrings.StatusReady;
        LegendText.Text = LocalizedStrings.MemoryColorLegend;
        EmptyText.Text = LocalizedStrings.Empty;
        Warrior1LegendText.Text = LocalizedStrings.Warrior1;
        Warrior2LegendText.Text = LocalizedStrings.Warrior2;
        StatusText.Text = LocalizedStrings.ReadyMessage;
        
        // Update ComboBox items
        ((System.Windows.Controls.ComboBoxItem)Warrior1Combo.Items[0]).Content = LocalizedStrings.DwarfBomber;
        ((System.Windows.Controls.ComboBoxItem)Warrior1Combo.Items[1]).Content = LocalizedStrings.ImpRunner;
        ((System.Windows.Controls.ComboBoxItem)Warrior1Combo.Items[2]).Content = LocalizedStrings.MouseScanner;
        ((System.Windows.Controls.ComboBoxItem)Warrior1Combo.Items[3]).Content = LocalizedStrings.GeminiReplicator;
        
        ((System.Windows.Controls.ComboBoxItem)Warrior2Combo.Items[0]).Content = LocalizedStrings.DwarfBomber;
        ((System.Windows.Controls.ComboBoxItem)Warrior2Combo.Items[1]).Content = LocalizedStrings.ImpRunner;
        ((System.Windows.Controls.ComboBoxItem)Warrior2Combo.Items[2]).Content = LocalizedStrings.MouseScanner;
        ((System.Windows.Controls.ComboBoxItem)Warrior2Combo.Items[3]).Content = LocalizedStrings.GeminiReplicator;
    }

    private void InitializeTimer() {
        _timer = new DispatcherTimer();
        _timer.Tick += Timer_Tick;
        UpdateTimerInterval();
    }

    private void UpdateTimerInterval() {
        if (_timer != null) {
            var cyclesPerSecond = (int)SpeedSlider.Value;
            _timer.Interval = TimeSpan.FromMilliseconds(1000.0 / cyclesPerSecond);
            SpeedLabel.Content = LocalizedStrings.CyclesPerSec(cyclesPerSecond);
        }
    }

    private void SpeedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) => UpdateTimerInterval();

    private void StartButton_Click(object sender, RoutedEventArgs e) {
        if (_battleRunning) {
            return;
        }

        InitializeBattle();
        StartBattle();
    }

    private void InitializeBattle() {
        _mars = new Mars(MemorySize);

        // Create warriors based on selection
        var warrior1 = CreateWarriorFromSelection(Warrior1Combo.SelectedIndex);
        var warrior2 = CreateWarriorFromSelection(Warrior2Combo.SelectedIndex);

        // Load warriors at different positions
        var spacing = MemorySize / 2;
        _mars.LoadWarrior(warrior1, 0);
        _mars.LoadWarrior(warrior2, spacing);

        // Subscribe to events
        _mars.InstructionExecuted += Mars_InstructionExecuted;
        _mars.WarriorDied += Mars_WarriorDied;

        // Update visualization
        MemoryView.Mars = _mars;
        MemoryView.UpdateVisualization();

        UpdateStatus();
    }

    private static Warrior CreateWarriorFromSelection(int index) => index switch {
        0 => Warrior.CreateDwarf(),
        1 => Warrior.CreateImp(),
        2 => Warrior.CreateMouse(),
        3 => Warrior.CreateGemini(),
        _ => Warrior.CreateDwarf()
    };

    private void StartBattle() {
        _battleRunning = true;
        StartButton.IsEnabled = false;
        StopButton.IsEnabled = true;
        Warrior1Combo.IsEnabled = false;
        Warrior2Combo.IsEnabled = false;
        
        StatusText.Text = LocalizedStrings.BattleInProgress;
        
        _timer?.Start();
    }

    private void StopButton_Click(object sender, RoutedEventArgs e) => StopBattle();

    private void StopBattle() {
        _battleRunning = false;
        _timer?.Stop();

        StartButton.IsEnabled = true;
        StopButton.IsEnabled = false;
        
        StatusText.Text = LocalizedStrings.BattleStopped;
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e) {
        StopBattle();

        _mars = null;
        MemoryView.Mars = null;

        CycleText.Text = "0";
        AliveCountText.Text = "0";
        Warrior1Status.Text = LocalizedStrings.StatusReady;
        Warrior2Status.Text = LocalizedStrings.StatusReady;
        
        Warrior1Combo.IsEnabled = true;
        Warrior2Combo.IsEnabled = true;
        
        StatusText.Text = LocalizedStrings.ReadyMessage;
    }

    private void Timer_Tick(object? sender, EventArgs e) {
        if (_mars == null || !_battleRunning) {
            return;
        }

        var continueSimulation = _mars.ExecuteCycle();

        MemoryView.UpdateVisualization();
        UpdateStatus();

        if (!continueSimulation) {
            EndBattle();
        }
    }

    private void Mars_InstructionExecuted(object? sender, MarsEventArgs e) => MemoryView.HighlightCell(e.ProgramCounter);

    private void Mars_WarriorDied(object? sender, WarriorDeathEventArgs e) => Dispatcher.Invoke(() => {
        if (e.WarriorId == 0) {
            Warrior1Status.Text = LocalizedStrings.StatusDefeated;
        } else if (e.WarriorId == 1) {
            Warrior2Status.Text = LocalizedStrings.StatusDefeated;
        }
    });

    private void UpdateStatus() {
        if (_mars == null) {
            return;
        }

        CycleText.Text = _mars.CurrentCycle.ToString();
        AliveCountText.Text = _mars.GetAliveWarriorCount().ToString();

        var aliveWarriors = _mars.GetAliveWarriors();

        if (aliveWarriors.Contains(0)) {
            Warrior1Status.Text = LocalizedStrings.StatusFighting;
        }

        if (aliveWarriors.Contains(1)) {
            Warrior2Status.Text = LocalizedStrings.StatusFighting;
        }
    }

    private void EndBattle() {
        StopBattle();

        if (_mars == null) {
            return;
        }

        var aliveWarriors = _mars.GetAliveWarriors();

        if (aliveWarriors.Count == 1) {
            var winner = aliveWarriors[0];
            StatusText.Text = LocalizedStrings.BattleEndedWinner(winner + 1, _mars.CurrentCycle);

            if (winner == 0) {
                Warrior1Status.Text = LocalizedStrings.StatusWinner;
            } else {
                Warrior2Status.Text = LocalizedStrings.StatusWinner;
            }
        } else {
            StatusText.Text = LocalizedStrings.BattleEndedDraw(_mars.CurrentCycle);
        }
    }
}
