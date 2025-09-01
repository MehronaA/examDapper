using System.Data;
using Domain.Entities;
using Infrastructure.Services;

var classroomService = new ClassroomService();
var newclassroom = new Classroom()
{
    Capacity = 10,
    RoomType = 2,
    Description = "Standard classroom"
};

var createdClassroom=classroomService.CreateClassroom(newclassroom);
if (createdClassroom > 0) Console.WriteLine("Classroom is created");
else Console.WriteLine("Classroom is not created");

var deleteClassroom = classroomService.DeleteClassroom(3);
if (deleteClassroom > 0) Console.WriteLine("Classroom is Deleted");
else Console.WriteLine("Classroom is not deleted");

var updateclassroom = new Classroom()
{
    ClassroomId = 2,
    Capacity = 60,
    RoomType = 2,
    Description = "Laboratory"
};
var classroomUpdate = classroomService.UpdateClassroom(updateclassroom);
if (classroomUpdate > 0) Console.WriteLine("Classroom is Updated");
else Console.WriteLine("Classroom is not updated");

var classrooms = classroomService.GetClassrooms();
Console.WriteLine("List of Classrooms");
Console.WriteLine("Id\tCapacity\tRoomType\tDescription\tCreatedAt\tUpdatedAt");
foreach (var classroom in classrooms)
{
    Console.WriteLine($"{classroom.ClassroomId}\t{classroom.Capacity}\t{classroom.RoomType}\t{classroom.Description}\t{classroom.CreatedAt}\t{classroom.UpdatedAt}");
}
Console.WriteLine("____________________________________________________________________________________");


var classService = new ClassService();

var newclass = new Classes()
{
    ClassName = "English 8B",
    SubjectId = 2,
    TeacherId = 3,
    ClassroomId = 1,
    Section = 'B'
};

var createClass = classService.CreateClass(newclass);
if (createClass > 0) Console.WriteLine("Class is created");
else Console.WriteLine("Class is not created");

var DeleteClass = classroomService.DeleteClassroom(2);
if (DeleteClass > 0) Console.WriteLine("Class is Deleted");
else Console.WriteLine("Class is not deleted");


var classUpdate = new Classes()
{
    ClassId = 3,
    ClassName = "Chemistry 10C",
    SubjectId = 3,
    TeacherId = 3,
    ClassroomId = 3,
    Section = 'C'
};
var updateClass = classService.UpdateClass(classUpdate);
if (updateClass > 0) Console.WriteLine("Class is Updated");
else Console.WriteLine("Class is not updated");

var classes = classService.GetClasses();
Console.WriteLine("List of Classrooms");
Console.WriteLine("ID\tClass Name\tSubject Id \tTeacher Id\tClassroomId\tSection\tCreated At\t Updated At");
foreach (var item in classes)
{
    Console.WriteLine($"{item.ClassId}\t{item.ClassName}\t{item.SubjectId}\t{item.TeacherId}\t{item.ClassroomId}\t{item.Section}\t{item.CreatedAt}\t{item.UpdatedAt}");
}
Console.WriteLine("____________________________________________________________________________________");


var parentService = new ParentService();

var newParent = new Parent()
{
    ParentCode = "P1001",
    ParentFullName = "Rahmonov Sharif",
    Email = "sharif.rahmonov@example.com",
    Phone = "+992900123456"
};
var createParent = parentService.CreateParent(newParent);
if (createParent > 0) Console.WriteLine("Parent is created");
else Console.WriteLine("Parent is not created");

var updateParent = new Parent()
{
    ParentId = 5,
    ParentCode = "P005",
    ParentFullName = "Juraeva Saidakhon",
    Email = "saida@example.com",
    Phone = "+992900001005"
};
var parentUpdate = parentService.UpdateParent(updateParent);
if (parentUpdate > 0) Console.WriteLine("Parent is Updated");
else Console.WriteLine("Parent is not updated");

var deleteParent = parentService.DeleteParent(1);
if (DeleteClass > 0) Console.WriteLine("Parent is Deleted");
else Console.WriteLine("Parent is not deleted");


var parents = parentService.GetParents();
Console.WriteLine("Id\tParent Code\tParent FullName\tEmail\tPhone\tCreate At\tUpdate At");
foreach (var parent in parents)
{
    Console.WriteLine($"{parent.ParentId}\t{parent.ParentCode}\t{parent.ParentFullName}\t{parent.Email}\t{parent.Phone}\t{parent.CreatedAt}\t{parent.UpdatedAt}");
}





