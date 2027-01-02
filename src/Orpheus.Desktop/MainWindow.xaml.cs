using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace Orpheus.Desktop;

public partial class MainWindow : Window
{
    private readonly MediaPlayer _player = new();
    private readonly DispatcherTimer _playbackTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private bool _isPlaying;

    public MainWindow()
    {
        InitializeComponent();
        _player.MediaOpened += OnMediaOpened;
        _player.MediaFailed += OnMediaFailed;
        _player.MediaEnded += OnMediaEnded;
        _playbackTimer.Tick += (_, _) => UpdatePlaybackTime();
        _playbackTimer.Start();
    }

    private void OnChooseAudio(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Escolher áudio para o Orpheus",
            Filter = "Áudio WAV ou MP3|*.wav;*.mp3|Todos os arquivos|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) == true)
            LoadAudio(dialog.FileName);
    }

    private static bool IsSupportedAudio(string path) =>
        string.Equals(Path.GetExtension(path), ".wav", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Path.GetExtension(path), ".mp3", StringComparison.OrdinalIgnoreCase);

    private void LoadAudio(string path)
    {
        if (!IsSupportedAudio(path) || !File.Exists(path))
        {
            StatusText.Text = "Escolha um arquivo WAV ou MP3 existente.";
            return;
        }

        try
        {
            var file = new FileInfo(path);
            _player.Close();
            _isPlaying = false;
            PlayButton.IsEnabled = false;
            PlayButton.Content = "▶  Reproduzir";
            PlaybackTime.Text = "00:00 / --:--";
            AudioName.Text = file.Name;
            AudioDetails.Text = $"{file.Extension.TrimStart('.').ToUpperInvariant()}  •  {file.Length / 1024d / 1024d:0.##} MB";
            AudioPath.Text = file.FullName;
            SelectedAudioPanel.Visibility = Visibility.Visible;
            StatusText.Text = "Carregando áudio para reprodução...";
            _player.Open(new Uri(file.FullName, UriKind.Absolute));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or UriFormatException)
        {
            PlayButton.IsEnabled = false;
            StatusText.Text = $"Não foi possível abrir o áudio: {error.Message}";
        }
    }

    private void OnDragOver(object sender, DragEventArgs e)
    {
        var files = e.Data.GetData(DataFormats.FileDrop) as string[];
        e.Effects = files is { Length: 1 } && IsSupportedAudio(files[0])
            ? DragDropEffects.Copy
            : DragDropEffects.None;
        e.Handled = true;
    }

    private void OnDrop(object sender, DragEventArgs e)
    {
        var files = e.Data.GetData(DataFormats.FileDrop) as string[];
        if (files is { Length: 1 })
            LoadAudio(files[0]);
        else
            StatusText.Text = "Arraste um arquivo WAV ou MP3 por vez.";
        e.Handled = true;
    }

    private void OnMediaOpened(object? sender, EventArgs e)
    {
        PlayButton.IsEnabled = true;
        StatusText.Text = "Áudio pronto. A transcrição será conectada na próxima etapa.";
        UpdatePlaybackTime();
    }

    private void OnMediaFailed(object? sender, ExceptionEventArgs e)
    {
        PlayButton.IsEnabled = false;
        StatusText.Text = $"Não foi possível reproduzir este arquivo: {e.ErrorException.Message}";
    }

    private void OnMediaEnded(object? sender, EventArgs e)
    {
        _player.Stop();
        _isPlaying = false;
        PlayButton.Content = "▶  Reproduzir";
        UpdatePlaybackTime();
    }

    private void OnPlayPause(object sender, RoutedEventArgs e)
    {
        if (_isPlaying)
        {
            _player.Pause();
            PlayButton.Content = "▶  Continuar";
        }
        else
        {
            _player.Play();
            PlayButton.Content = "Ⅱ  Pausar";
        }
        _isPlaying = !_isPlaying;
    }

    private void OnStop(object sender, RoutedEventArgs e)
    {
        _player.Stop();
        _isPlaying = false;
        PlayButton.Content = "▶  Reproduzir";
        UpdatePlaybackTime();
    }

    private void UpdatePlaybackTime()
    {
        var total = _player.NaturalDuration.HasTimeSpan
            ? FormatTime(_player.NaturalDuration.TimeSpan)
            : "--:--";
        PlaybackTime.Text = $"{FormatTime(_player.Position)} / {total}";
    }

    private static string FormatTime(TimeSpan time) =>
        $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";

    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _playbackTimer.Stop();
        _player.Close();
    }
}
