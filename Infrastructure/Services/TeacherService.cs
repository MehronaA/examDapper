using System;
using System.Runtime.CompilerServices;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Services;

public class TeacherService : ITeacherService
{
    private readonly DataContext _context = new();

    public int CreateTeacher(Teacher teacher)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into teacher(teacherCode,teacherFullName,gender,dob,email,phone,isActive,joinDate,workingDays) values(@teacherCode,@teacherFullName,@gender,@dob,@email,@phone,@isActive,@joinDate,@workingDays)";
        var result = connection.Execute(cmd, teacher);
        return result;
    }

    public int DeleteTeacher(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from teacher where teacherId=@id";
        var result = connection.Execute(cmd, new { id });
        return result;
    }

    public List<Teacher> GetTeachers()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from teacher";
        var teachers = connection.Query<Teacher>(cmd).ToList();
        return teachers;
    }

    public int UpdateTeacher(Teacher teacher)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update teacher set teacherCode=@teacherCode,teacherFullName=@teacherFullName,gender=@gender,dob=@dob,email=@email,phone=@phone,isActive=@isActive,joinDate=@joinDate,workingDays=@workingDays where teacherId=@teacherId";
        var result = connection.Execute(cmd, teacher);
        return result;
    }
    
}
