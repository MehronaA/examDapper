using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Services;

public class ClassroomService : IClassroomService
{
    private readonly DataContext _context = new();
    public int CreateClassroom(Classroom classroom)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd ="insert into classroom(capacity,roomType,description) values(@capacity,@roomType,@description)";
        var result = connection.Execute(cmd, classroom);
        return result;

    }

    public int DeleteClassroom(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd ="delete from classroom where classroomId=@id";
        var result = connection.Execute(cmd, new { id});
        return result;
    }

    public List<Classroom> GetClassrooms()
    {
         using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from classroom";
        return connection.Query<Classroom>(cmd).ToList();
    }

    public int UpdateClassroom(Classroom classroom)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd ="update classroom set capacity=@capacity,roomType=@roomType,description=@description where classroomId=@classroomId";
        var result = connection.Execute(cmd, classroom);
        return result;
    }
}
