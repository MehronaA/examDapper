using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentParentService
{
    List<StudentParent> GetStudentParents();
    int CreateStudentParent(StudentParent studentParent);
    int UpdateStudentParent(StudentParent studentParent);
    int DeleteStudentParent(int id);

}
