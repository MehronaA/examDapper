using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Services;

public class SchoolService : ISchoolService
{
    private readonly DataContext _context = new();
    public int CreateSchool(School school)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into school(schoolTitle,levelCount,isActive) values(@schoolTitle,@levelCount,@isActive)";
        var result = connection.Execute(cmd, school);
        return result;
    }

    public int DeleteSchool(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from school where schoolId=@id";
        var result = connection.Execute(cmd, new { id});
        return result;
    }

    public List<School> GetSchools()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from school";
        var schools = connection.Query<School>(cmd).ToList();
        return schools;
    }

    public int UpdateSchool(School school)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update school set schoolTitle=@schoolTitle,levelCount=@levelCount,isActive=@isActive where schoolId=@schoolId";
        var result = connection.Execute(cmd, school);
        return result;
    }
}
