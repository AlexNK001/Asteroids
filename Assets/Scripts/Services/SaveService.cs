using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public sealed class SaveService : IDisposable
{
    private readonly SignalBus _signalBus;
    private readonly BodiesData _bodiesData;
    private Data _data;

    public SaveService(SignalBus signalBus, BodiesData bodiesData, Data saveData)
    {
        _signalBus = signalBus;
        _bodiesData = bodiesData;
        _data = saveData;

        _signalBus.Subscribe<LoadSignal>(OnLoading);
        _signalBus.Subscribe<SaveSignal>(OnSave);
    }

    private void OnLoading()
    {
        var dataReader = new DataSaveLoader();
        _data = dataReader.Read();

        var score = _data.ScoreData ?? new ScoreData(score: 0);
        var ship = _data.ShipData ?? new ShipData(currentHealth: 3, isInvulnerability: false);
        var weapon = _data.WeaponData ?? new WeaponData(isLaserEnabled: false);
        var gameFlow = _data.GameFlowData ?? new GameFlowData(isPlaying: true);
        var velocityData = _data.VelocityData ?? new VelocityData(0f, 1f);

        _signalBus.Fire(new LoadSignal(_data));
        Debug.Log("Load");//
    }

    private void OnSave()
    {
        var dataReader = new DataSaveLoader();

        _data.EntityTransformSubData = GetEntityTransforms();

        dataReader.Save(_data);
        Debug.Log("Save from service");//
    }

    public void Dispose()
    {
        _signalBus.Unsubscribe<LoadSignal>(OnLoading);
        _signalBus.Unsubscribe<SaveSignal>(OnSave);
    }

    private List<EntityTransformSubData> GetEntityTransforms()
    {
        List<EntityTransformSubData> entityTransforms = new();

        for (var i = 0; i < _bodiesData.Count; i++)
        {
            var body = _bodiesData[i];
            var data = new EntityTransformSubData(body.transform);
            entityTransforms.Add(data);
        }

        return entityTransforms;
    }
}