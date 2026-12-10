using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeMabagementApi.Model;
using EmployeeMabagementApi.data;
[ApiController]
[Route("Api/[controller]")]
public class StudentController : ControllerBase
{
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // This is Sync method

        // [HttpGet]
        // public IActionResult GetStudents()
        // {
        //     return Ok (_context.Students.ToList());  
        // }


    //     [HttpGet("{id}")]
    //     public IActionResult GetStudentById(int id)
    //     {
    //     var student= _context.Students.Find(id);
    //     if (student == null)
    //     {
    //         return NotFound("Student not found");
    //     }
    //     return Ok(student);
    //     }

    //     [HttpPost]
    //     public IActionResult AddStudent(Student student)
    //     {
    //         if(String.IsNullOrWhiteSpace(student.Name)){
    //             return BadRequest("Name should not be Null");
    //         }
    //         if(student.Age<=0){
    //             return BadRequest("Age should be greater then 0");
    //         }
    //         if(_context.Students.Any(s=>s.Id==student.Id)){
    //             return BadRequest("Id should be unique");
    //         }
    //         _context.Students.Add(student);
    //         _context.SaveChanges();
    //         return Ok(student);
    //     }

    //     [HttpPut("{id}")] 
    //     public IActionResult UpdateStudent(int id, Student updateStudent)
    // {
    //     var student =_context.Students.Find(id);
    //     if(student==null){
    //         return NotFound("Student not found");
    //     }
    //     if(String.IsNullOrWhiteSpace(updateStudent.Name)){
    //         return BadRequest("Name should not Null");
    //     }
    //     if(updateStudent.Age<=0){
    //         return BadRequest("Invalid Age");
    //     }
    //     student.Name=updateStudent.Name;
    //     student.Age=updateStudent.Age;
    //     student.Course=updateStudent.Course;
    //     _context.SaveChanges();
    //     return Ok(student);
    // }


    // [HttpDelete ("{id}")]
    
    // public IActionResult deleteStudent(int id)
    // {
    //     var student = _context.Students.Find(id);
    //     if (student == null)
    //     {
    //         return NotFound ("Student Not present");
    //     }
    //     _context.Students.Remove(student);
    //     _context.SaveChanges();
    //     return Ok ("student Deleted");
    // }

    // [HttpGet ("Adult")]
    // public IActionResult actionResult()
    // {
    //     var students= _context.Students.Where(s=>s.Age>=18).ToList();
    //     return Ok(students);
    // }

    // [HttpGet ("count")]
    // public IActionResult countResult()
    // {
    //     var count= _context.Students.Count();
    //     return Ok(count);
    // }

    // [HttpGet ("Sorted")]
    // public IActionResult GetResult()
    // {
    //     var students= _context.Students.OrderBy(s=>s.Name).ToList();
    //     return Ok(students);
    // }


        // this Async Method

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            return Ok (await _context.Students.ToListAsync());  
        }
    
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
        var student= await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound("Student not found");
        }
        return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(Student student)
        {
            if(String.IsNullOrWhiteSpace(student.Name)){
                return BadRequest("Name should not be Null");
            }
            if(student.Age<=0){
                return BadRequest("Age should be greater then 0");
            }
            if(await _context.Students.AnyAsync(s=>s.Id==student.Id)){
                return BadRequest("Id should be unique");
            }
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> UpdateStudent(int id, Student updateStudent)
    {
        var student =await _context.Students.FindAsync(id);
        if(student==null){
            return NotFound("Student not found");
        }
        if(String.IsNullOrWhiteSpace(updateStudent.Name)){
            return BadRequest("Name should not Null");
        }
        if(updateStudent.Age<=0){
            return BadRequest("Invalid Age");
        }
        student.Name=updateStudent.Name;
        student.Age=updateStudent.Age;
        student.Course=updateStudent.Course;
        await _context.SaveChangesAsync();
        return Ok(student);
    }


    [HttpDelete ("{id}")]
    
    public async Task<IActionResult> deleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound ("Student Not present");
        }
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return Ok ("student Deleted");
    }

    [HttpGet ("Adult")]
    public async Task<IActionResult> actionResult()
    {
        var students= await _context.Students.Where(s=>s.Age>=18).ToListAsync();
        return Ok(students);
    }

    [HttpGet ("count")]
    public async Task<IActionResult> countResult()
    {
        var count= await _context.Students.CountAsync();
        return Ok(count);
    }

    [HttpGet ("sorted")]
    public async Task<IActionResult> GetResult()
    {
        var students= await _context.Students.OrderBy(s=>s.Name).ToListAsync();
        return Ok(students);
    }

    [HttpGet ("names")]
    public async Task<IActionResult> GetName()
    {
        var name= await _context.Students.Select(s=>s.Name).ToListAsync();
        return Ok (name);
    }
    [HttpGet ("Min")]
    public async Task<IActionResult> MinAge()
    {
        var age=await _context.Students.MinAsync(s=>s.Age);
        return Ok(age);
    }
    [HttpGet ("avg")]
    public async Task<IActionResult> AvgAge()
    {
        var age=await _context.Students.AverageAsync(s=>s.Age);
        return Ok(age);
    }

    [HttpGet ("countCourse")]
    public async Task<IActionResult> CountCourse()
    {
        var result=await _context.Students.GroupBy(s => s.Course).Select(g => new
        {
            course =g.Key,
            count =g.Count()
        }).ToListAsync();

        return Ok(result);
    }
}
