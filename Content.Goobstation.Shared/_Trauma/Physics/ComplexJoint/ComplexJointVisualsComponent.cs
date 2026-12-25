// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Physics;
namespace Content.Goobstation.Shared._Trauma.Physics.ComplexJoint;

/// <summary>
/// Works like JointVisualsComponent, but supports multiple targets and more customization.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ComplexJointVisualsComponent : Component
{
    [DataField, AutoNetworkedField]
    public Dictionary<NetEntity, ComplexJointVisualsData> Data = new(); // Target -> Data (no more than 1 beam per target)
}

[Serializable, NetSerializable, DataRecord]
public sealed partial class ComplexJointVisualsData(
    string id,
    SpriteSpecifier sprite,
    float? maxRange)
{
    public ComplexJointVisualsData() : this(string.Empty, SpriteSpecifier.Invalid, null) { }

    /// <summary>
    /// Kept for the medigun, which used the older Goobstation constructor.
    /// </summary>
    public ComplexJointVisualsData(string id,
        SpriteSpecifier sprite,
        Color color,
        SpriteSpecifier? startSprite = null,
        SpriteSpecifier? endSprite = null,
        TimeSpan? creationTime = null)
        : this(id, sprite, null)
    {
        Color = color;
        StartSprite = startSprite;
        EndSprite = endSprite;
        CreationTime = creationTime;
    }

    public SpriteSpecifier? StartSprite;

    public SpriteSpecifier? EndSprite;

    public SpriteSpecifier Sprite = sprite;

    public Color Color = Color.White;

    public string Id = id;

    public TimeSpan? CreationTime;

    public TimeSpan? Duration;

    public Vector2 Scale = Vector2.One;

    public float? MaxRange = maxRange;

    #region Collision

    public bool ShouldCollide = true;

    public bool CollisionIgnoreTarget = true;

    public bool CollisionIgnoreParent;

    public bool ReturnOnFirstHit;

    public CollisionGroup CollisionMask = CollisionGroup.Opaque;

    #endregion

    /// <summary>
    /// Will this render/calculate collisions from origin to target (default) or from target to origin
    /// </summary>
    public bool ReverseBeam;
}
