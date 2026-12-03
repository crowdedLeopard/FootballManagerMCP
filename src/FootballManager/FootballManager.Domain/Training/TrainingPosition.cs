namespace FootballManager.Domain.Training;

/// <summary>The training positions and roles the game offers a player (his "Position/Role" training menu).</summary>
public class TrainingPositionChoice
{
    /// <summary>An FM code, e.g. "DC", "WBL", "AMR", "ST".</summary>
    public string Position { get; set; } = string.Empty;

    /// <summary>The menu's index of the position.</summary>
    public int Index { get; set; }

    /// <summary>The roles offered there, in the menu's order (their index is the role's place).</summary>
    public List<string> Roles { get; set; } = [];
}

/// <summary>An out-of-possession role the game offers a player for training.</summary>
public class OutOfPossessionRoleChoice
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>What a player trains in now, and the choices he has.</summary>
public class TrainingPositionState
{
    public bool CanEdit { get; set; }
    public bool OutOfPossessionCanEdit { get; set; }
    public List<TrainingPositionChoice> Positions { get; set; } = [];
    public List<OutOfPossessionRoleChoice> OutOfPossessionRoles { get; set; } = [];
}

/// <summary>A planned or applied change to a player's training position, role and out-of-possession role.</summary>
public class TrainingPositionChange
{
    public bool Applied { get; set; }
    public int PlayerId { get; set; }
    public string Name { get; set; } = string.Empty;

    public string? PositionFrom { get; set; }
    public string? RoleFrom { get; set; }
    public string? OutOfPossessionRoleFrom { get; set; }

    public string? PositionTo { get; set; }
    public string? RoleTo { get; set; }
    public string? OutOfPossessionRoleTo { get; set; }

    /// <summary>Once applied: whether the game shows each change (null where nothing was asked).</summary>
    public bool? PositionAndRoleDone { get; set; }
    public bool? OutOfPossessionRoleDone { get; set; }

    public List<string> Notes { get; set; } = [];
}
