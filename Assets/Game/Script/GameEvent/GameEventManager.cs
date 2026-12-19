using System.Collections.Generic;
using UnityEngine;

public class GameEventManager : MonoBehaviour
{
    private static GameEventManager _instance;
    public static GameEventManager Instance => _instance;

    private readonly Dictionary<string, GameEventBase> _gameEvents = new Dictionary<string, GameEventBase>();

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public void Register(GameEventBase gameEvent)
    {
        if (!_gameEvents.ContainsKey(gameEvent.ID))
        {
            _gameEvents.Add(gameEvent.ID, gameEvent);
        }
    }

    public void Unregister(GameEventBase gameEvent)
    {
        if (_gameEvents.ContainsKey(gameEvent.ID))
        {
            _gameEvents.Remove(gameEvent.ID);
        }
    }

    public void TriggerEvent(string id)
    {
        if (_gameEvents.TryGetValue(id, out GameEventBase gameEvent))
        {
            gameEvent.Trigger();
        }
    }

    public void FinishEvent(string id)
    {
        if (_gameEvents.TryGetValue(id, out GameEventBase gameEvent))
        {
            gameEvent.Finish();
        }
    }
}