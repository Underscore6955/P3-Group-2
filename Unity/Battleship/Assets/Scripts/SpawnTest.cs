using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnTest : MonoBehaviour
{
    public Spawnboats spawner;

    void Update()
    {
        var tastatur = Keyboard.current;
        if (tastatur == null) return;

        if (tastatur.digit1Key.wasPressedThisFrame) spawner.SpawnBaad(spawner.skibe[0]);
        if (tastatur.digit2Key.wasPressedThisFrame) spawner.SpawnBaad(spawner.skibe[1]);
        if (tastatur.digit3Key.wasPressedThisFrame) spawner.SpawnBaad(spawner.skibe[2]);
        if (tastatur.digit4Key.wasPressedThisFrame) spawner.SpawnBaad(spawner.skibe[3]);
        if (tastatur.digit5Key.wasPressedThisFrame) spawner.SpawnBaad(spawner.skibe[4]);

        if (tastatur.spaceKey.wasPressedThisFrame)
            spawner.SpawnBaad(spawner.skibe[4], 0, 0, true);
    }
}