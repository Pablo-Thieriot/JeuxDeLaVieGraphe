using System;
public class Cell
{
    private bool _isAlive;
    public bool isAlive { get { return _isAlive; } set { _isAlive = value; } }
    

    private bool _nextState;
    public bool nextState
    {
        get { return _nextState; }
        set { _nextState = value; }
    }
    public Cell(bool state)
    {
        this._isAlive = state;
    }
    public void ComeAlive()
    {
        nextState = true;
    }
    public void PassAway()
    {
        nextState = false;

    }
    public void Update()
    {
        _isAlive = nextState;
    }
}