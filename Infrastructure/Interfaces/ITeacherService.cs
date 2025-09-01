using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ITeacherService
{
    List<Teacher> GetTeachers();
    int CreateTeacher(Teacher teacher);
    int UpdateTeacher(Teacher teacher);
    int DeleteTeacher(int id );
}
