using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Services;

public class ClassService : IClassService
{
     private readonly DataContext _context = new();
    public int CreateClass(Classes classes)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into classes(className,subjectId,teacherId,classroomId,section) values(@className,@subjectId,@teacherId,@classroomId,@section)";
        var result = connection.Execute(cmd, classes);
        return result;
    }

    public int DeleteClass(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from classes where classId=@id";
        var result = connection.Execute(cmd, new{id});
        return result;
    }

    public List<Classes> GetClasses()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from classes";
        var classes = connection.Query<Classes>(cmd).ToList();
        return classes;
    }

    public int UpdateClass(Classes classes)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update classes set className=@className,subjectId=@subjectId,teacherId=@teacherId,classroomId=@classroomId,section=@section where classId=@classId";
        var result = connection.Execute(cmd, classes);
        return result;
    }
}
