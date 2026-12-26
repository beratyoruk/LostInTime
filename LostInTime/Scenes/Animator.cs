namespace LostInTime.Scenes;

/// <summary>Hareketlerin hızlanma ve yavaşlama biçimleri. t ve sonuç 0-1 arasındadır.</summary>
public static class Ease
{
    /// <summary>Yavaş başlar, hızlanır, yavaşlayarak durur.</summary>
    public static double InOut(double t) => t * t * (3 - 2 * t);

    /// <summary>Hızlı başlar, yavaşlayarak durur.</summary>
    public static double Out(double t) => 1 - (1 - t) * (1 - t);

    /// <summary>Hedefi biraz geçip geri oturur (yerine "tık" diye oturan parçalar için).</summary>
    public static double Back(double t)
    {
        double s = t - 1;
        return 1 + 2.2 * s * s * s + 1.2 * s * s;
    }
}

/// <summary>
/// Süreli hareketleri oyun döngüsüne bağlar. Hareketler "await" ile sıraya konabildiği için
/// sahnelerdeki kod hikâye gibi okunur:
/// <code>await Tik.WalkTo(köprü); await Animator.Wait(0.5); await BuildBridge();</code>
/// Yeni iş parçacığı kullanılmaz; her şey arayüz iş parçacığında, Update çağrıldıkça ilerler.
/// </summary>
public class Animator
{
    private class Animation
    {
        public required double Duration { get; init; }
        public required Action<double> Apply { get; init; }
        public TaskCompletionSource Completion { get; } = new();
        public double Elapsed { get; set; }
    }

    private readonly List<Animation> _animations = new();

    /// <summary>apply metodunu süre boyunca 0'dan 1'e ilerleyen değerlerle çağırır.</summary>
    public Task Run(double seconds, Action<double> apply)
    {
        var animation = new Animation { Duration = Math.Max(0.001, seconds), Apply = apply };
        apply(0);
        _animations.Add(animation);
        return animation.Completion.Task;
    }

    public Task Wait(double seconds) => Run(seconds, _ => { });

    /// <summary>Oyun döngüsünün her karesinde bir kez çağrılır.</summary>
    public void Update(double elapsedSeconds)
    {
        foreach (Animation animation in _animations.ToArray())
        {
            animation.Elapsed += elapsedSeconds;
            animation.Apply(Math.Min(1, animation.Elapsed / animation.Duration));
            if (animation.Elapsed >= animation.Duration && _animations.Remove(animation))
                animation.Completion.SetResult(); // "await" bekleyen kod buradan devam eder
        }
    }

    /// <summary>Oyundan çıkılınca yarım kalan hareketler bırakılır; bekleyen kod artık çalışmaz.</summary>
    public void Clear() => _animations.Clear();
}
