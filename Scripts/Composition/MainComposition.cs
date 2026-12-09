using Dev3.World;
using Dev3.Window;
using Godot;

namespace Dev3.Composition;

/// <summary>
/// Connects scene-level actors without making them search the Scene Tree for each other.
/// </summary>
public partial class MainComposition : Node2D
{
    /// <inheritdoc/>
    public override void _Ready()
    {
        PlayerComposition? player = GetRequiredChild<PlayerComposition>("Player");
        Enemy? enemy = GetRequiredChild<Enemy>("Enemy");
        MouseCaptureManager? mouseCaptureManager =
            GetRequiredChild<MouseCaptureManager>("MouseCaptureManager");

        if (player is null || enemy is null || mouseCaptureManager is null)
        {
            return;
        }

        player.InitializeWindowInput(mouseCaptureManager);
        enemy.Initialize(player);
    }

    private T? GetRequiredChild<T>(string path) where T : Node
    {
        T? child = GetNodeOrNull<T>(path);

        if (child is null)
        {
            GD.PushError(
                $"{nameof(MainComposition)} at '{GetPath()}' requires '{path}' "
                + $"to be a child dependency of type {typeof(T).Name}.");
        }

        return child;
    }
}
