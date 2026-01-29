using System.Windows;
using System.Windows.Threading;
using CoreWars.Core;

namespace CoreWars;

public partial class MainWindow : Window
{
    private Mars? _mars;
    private DispatcherTimer? _timer;
    private bool _battleRunning;
    private const int MemorySize = 8000;

    public MainWindow()
    {
        InitializeComponent();
        InitializeTimer();
        SpeedSlider.ValueChanged += SpeedSlider_ValueChanged;
    }

    private void InitializeTimer()
    {
        _timer = new DispatcherTimer();
        _timer.Tick += Timer_Tick;
        UpdateTimerInterval();
    }

    private void UpdateTimerInterval()
    {
        if (_timer != null)
        {
            int cyclesPerSecond = (int)SpeedSlider.Value;
            _timer.Interval = TimeSpan.FromMilliseconds(1000.0 / cyclesPerSecond);
            SpeedLabel.Content = $"{cyclesPerSecond} cycles/sec";
        }
    }

    private void SpeedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateTimerInterval();
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        if (_battleRunning)
            return;

        InitializeBattle();
        StartBattle();
    }

    private void InitializeBattle()
    {
        _mars = new Mars(MemorySize);

        // Create warriors based on selection
        Warrior warrior1 = CreateWarriorFromSelection(Warrior1Combo.SelectedIndex);
        Warrior warrior2 = CreateWarriorFromSelection(Warrior2Combo.SelectedIndex);

        // Load warriors at different positions
        int spacing = MemorySize / 2;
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

    private static Warrior CreateWarriorFromSelection(int index)
    {
        return index switch
        {
            0 => Warrior.CreateDwarf(),
            1 => Warrior.CreateImp(),
            2 => Warrior.CreateMouse(),
            3 => Warrior.CreateGemini(),
            _ => Warrior.CreateDwarf()
        };
    }

    private void StartBattle()
    {
        _battleRunning = true;
        StartButton.IsEnabled = false;
        StopButton.IsEnabled = true;
        Warrior1Combo.IsEnabled = false;
        Warrior2Combo.IsEnabled = false;
        
        StatusText.Text = "Battle in progress...";
        
        _timer?.Start();
    }

    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        StopBattle();
    }

    private void StopBattle()
    {
        _battleRunning = false;
        _timer?.Stop();
        
        StartButton.IsEnabled = true;
        StopButton.IsEnabled = false;
        
        StatusText.Text = "Battle stopped";
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        StopBattle();
        
        _mars = null;
        MemoryView.Mars = null;
        
        CycleText.Text = "0";
        AliveCountText.Text = "0";
        Warrior1Status.Text = "Status: Ready";
        Warrior2Status.Text = "Status: Ready";
        
        Warrior1Combo.IsEnabled = true;
        Warrior2Combo.IsEnabled = true;
        
        StatusText.Text = "Ready - Select warriors and click Start Battle";
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (_mars == null || !_battleRunning)
            return;

        bool continueSimulation = _mars.ExecuteCycle();
        
        MemoryView.UpdateVisualization();
        UpdateStatus();

        if (!continueSimulation)
        {
            EndBattle();
        }
    }

    private void Mars_InstructionExecuted(object? sender, MarsEventArgs e)
    {
        MemoryView.HighlightCell(e.ProgramCounter);
    }

    private void Mars_WarriorDied(object? sender, WarriorDeathEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            if (e.WarriorId == 0)
            {
                Warrior1Status.Text = "Status: DEFEATED";
            }
            else if (e.WarriorId == 1)
            {
                Warrior2Status.Text = "Status: DEFEATED";
            }
        });
    }

    private void UpdateStatus()
    {
        if (_mars == null)
            return;

        CycleText.Text = _mars.CurrentCycle.ToString();
        AliveCountText.Text = _mars.GetAliveWarriorCount().ToString();

        var aliveWarriors = _mars.GetAliveWarriors();
        
        if (aliveWarriors.Contains(0))
            Warrior1Status.Text = "Status: Fighting";
        
        if (aliveWarriors.Contains(1))
            Warrior2Status.Text = "Status: Fighting";
    }

    private void EndBattle()
    {
        StopBattle();

        if (_mars == null)
            return;

        var aliveWarriors = _mars.GetAliveWarriors();

        if (aliveWarriors.Count == 1)
        {
            int winner = aliveWarriors[0];
            StatusText.Text = $"Battle ended - Warrior {winner + 1} wins after {_mars.CurrentCycle} cycles!";
            
            if (winner == 0)
            {
                Warrior1Status.Text = "Status: WINNER!";
            }
            else
            {
                Warrior2Status.Text = "Status: WINNER!";
            }
        }
        else
        {
            StatusText.Text = $"Battle ended in a draw after {_mars.CurrentCycle} cycles";
        }
    }
}
