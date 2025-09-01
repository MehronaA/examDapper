using System;

namespace Domain.Entities;

public class Teacher
{
public int TeacherId { get; set; }
public string TeacherCode { get; set; }
public string TeacherFullName { get; set; }
public int Gender { get; set; }
public DateOnly Dob { get; set; }
public string Email { get; set; }
public string Phone { get; set; }
public bool IsActive { get; set; }
public DateOnly JoinDate { get; set; }
public int WorkingDays { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }
}
