using specify_client.data;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace specify_client.Frontend.EndScreen
{
    public sealed class ProgramResultViewModel : INotifyPropertyChanged, IDisposable
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public ProgramResultViewModel()
        {
            Cache.ProgramDoneStateChanged += Cache_ProgramDoneStateChanged;
        }

        private void Cache_ProgramDoneStateChanged(object sender, ProgramDoneState? e)
        {
            OnPropertyChanged(nameof(ProgramDoneCurrentState));
        }

        public void Dispose()
        {
            Cache.ProgramDoneStateChanged -= Cache_ProgramDoneStateChanged;
        }

        private static readonly string[] animationGifImages = { "/Frontend/Images/RunLoops/loop1.gif", "/Frontend/Images/RunLoops/loop2.gif" };

        public ProgramDoneState? ProgramDoneCurrentState => Cache.ProgramDoneState;

        public string AnimationGifSource { get; private set; } = animationGifImages[new Random().Next(2)];
    }
}
