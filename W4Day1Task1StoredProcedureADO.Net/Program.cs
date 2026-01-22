class Program
{
    static void Main()
    {
        StudentCRUD student = new StudentCRUD();

        student.InsertStudent("Rashad", "CP", 23);
        student.ViewStudents();
        student.UpdateStudent(1, "Swalih", 21);
        student.DeleteStudent(5);
    }
}
