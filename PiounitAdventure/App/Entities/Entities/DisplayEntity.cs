namespace PiounitAdventure;

public class DisplayEntity : Entity
{

    public bool Displayed => _run;
    private bool _run;
    
    private float _progress;
    private float _delay;
    
    public DisplayEntity(Vector2 position) : base([""], position) { }

    public void DisplayForDelay(string text, float delay)
    {
        _delay = delay;
        _progress = 0;
        _run = true;
        Content = [text];
    }

    public override void Action()
    {
        if (!_run) return;
        base.Action();
        
        _progress += GameManager.Instance.DeltaTimeSecond;
        
        if (_progress >= _delay)
        {
            Destroy(true);
            Content = [" "];
            _run = false;
        }
    }
}