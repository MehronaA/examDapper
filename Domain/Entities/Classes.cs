using System;

namespace Domain.Entities;

public class Classes
{
public int ClassId { get; set; }
public string ClassName { get; set; }
public int SubjectId { get; set; }
public int TeacherId { get; set; }
public int ClassroomId { get; set; }
public char Section { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }
}
