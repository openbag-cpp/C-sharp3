using System;
namespace lab7;

internal class Schduler
{
    private int _id;
    private int _priority;
    private string _time;
    private string _title;
    private bool _isCompleted;

    public Schduler()
    {
        this._id = 0;
        this._priority = 1;
        this._time = "00:00";
        this._title = "Новая задача";
        this._isCompleted = false;
    }

    public Schduler(int id,
    int priority, string time, string title, bool isCompleted)
    {
        this._id = id;
        this._priority = priority;
        this._time = time;
        this._title = title;
        this._isCompleted = isCompleted;
    }

    public Schduler(Schduler other)
    {
        this._id = other._id;
        this._priority = other._priority;
        this._time = other._time;
        this._title = other._title;
        this._isCompleted = other._isCompleted;
    }

    public int Id
    {
        get
        {
            return _id;
        }
        set
        {
            _id = value;
        }
    }

    public int Priority
    {
        get
        {
            return _priority;
        }
        set
        {
            _priority = value;
        }
    }

    public string Time
    {
        get
        {
            return _time;
        }
        set
        {
            _time = value;
        }
    }

    public string Title
    {
        get
        {
            return _title;
        }
        set
        {
            _title = value;
        }
    }

    public bool IsCompleted
    {
        get
        {
            return _isCompleted;
        }
        set
        {
            _isCompleted = value;
        }
    }

    public override string ToString()
    {
        string status;
        if (_isCompleted) status = "[V]";
        else status = "[ ]";

        return _id + "\t" + status + " "
        + _title + " | Время: " + _time + " | Приор: " + _priority;
    }
}
