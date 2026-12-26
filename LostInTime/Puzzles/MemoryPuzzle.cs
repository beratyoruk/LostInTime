namespace LostInTime.Puzzles;

public record MemoryData(int Books, int StartLength, int EndLength);

public enum PressResult { Wrong, Correct, RoundCompleted, Solved }

/// <summary>
/// 1. bölüm: kitaplar sırayla parlar, oyuncu aynı sırayla dokunur.
/// Her turda sıra bir kitap uzar; EndLength uzunluğundaki sıra da bilinince bulmaca çözülür.
/// </summary>
public class MemoryPuzzle : Puzzle
{
    private readonly MemoryData _data;
    private readonly Random _random;
    private readonly List<int> _sequence = new();
    private int _length;
    private int _progress;
    private bool _isSolved;

    public MemoryPuzzle(MemoryData data, Random random)
    {
        if (data.Books < 2 || data.StartLength < 1 || data.EndLength < data.StartLength)
            throw new InvalidDataException("Hafıza bulmacasının verisi hatalı.");
        _data = data;
        _random = random;
        Reset();
    }

    public int BookCount => _data.Books;
    public override bool IsSolved => _isSolved;

    /// <summary>Bu turda parlayacak kitapların sırası.</summary>
    public IReadOnlyList<int> CurrentSequence => _sequence.Take(_length).ToList();

    /// <summary>Bu turda doğru dokunulan kitap sayısı.</summary>
    public int Progress => _progress;

    public int Round => _length - _data.StartLength + 1;
    public int RoundCount => _data.EndLength - _data.StartLength + 1;

    /// <summary>İpucu: dokunulması gereken sıradaki kitap.</summary>
    public int NextBook => _sequence[Math.Min(_progress, _length - 1)];

    public override void Reset()
    {
        _sequence.Clear();
        while (_sequence.Count < _data.EndLength)
        {
            int book = _random.Next(_data.Books);
            // Aynı kitap art arda gelmez; yoksa iki parlama tek parlama gibi görünürdü.
            if (_sequence.Count == 0 || _sequence[^1] != book)
                _sequence.Add(book);
        }
        _length = _data.StartLength;
        _progress = 0;
        _isSolved = false;
    }

    public override void Solve() => _isSolved = true;

    public PressResult Press(int book)
    {
        if (_isSolved)
            return PressResult.Solved;
        if (book != _sequence[_progress])
        {
            _progress = 0; // aynı sıra baştan gösterilir
            return PressResult.Wrong;
        }

        _progress++;
        if (_progress < _length)
            return PressResult.Correct;

        _progress = 0;
        if (_length < _data.EndLength)
        {
            _length++;
            return PressResult.RoundCompleted;
        }
        _isSolved = true;
        return PressResult.Solved;
    }
}
