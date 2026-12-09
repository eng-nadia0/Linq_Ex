
// static void PrintNames<T>(IEnumerable<T> names)
// {
//     foreach (var name in names)
//         Console.WriteLine(name);
// }


// //Names of students from Minya, sorted alphabetically.
// var miniaStudents = ExerciseData.Students
//     .Where(s => s.City == "Minya")
//     .OrderBy(s => s.Name)
//     .Select(s => s.Name);          

// PrintNames(miniaStudents);



//  //Names and grades of students who passed (Grade >= 50), sorted by grade descending.

// var passedStudents=ExerciseData.Students
// .Where(p=>p.Grade>=50)
// .OrderByDescending(p=>p.Grade)
// .Select(p=>p.Name+": "+p.Grade);

// Console.WriteLine("//////////////////");
// PrintNames(passedStudents);


// //Names of students whose grade is between 60 and 90, sorted by name.

// var Stut=ExerciseData.Students
// .Where(p=>p.Grade>60&&p.Grade<90)
// .OrderBy(p=>p.Name)
// .Select(p=>p.Name+": "+p.Grade);
// Console.WriteLine("//////////////////");
// PrintNames(Stut);



// var Res=from f in ExerciseData.Students
// where f.Grade>60 && f.Grade<90
// orderby f.Name
// select f.Name+": "+f.Grade;
// Console.WriteLine("//////////////////");
// PrintNames(Res);


// //indexing where => not found in Query expression 

// var indexedStudents=ExerciseData.Students
// .Where((s,ind)=>s.Grade>60 && s.Grade<90 &&ind>5)
// .OrderBy(s=>s.Name)
// .Select(s=>s.Name+": "+s.Grade);
// Console.WriteLine("//////////////////");
// PrintNames(indexedStudents);


// //indexing select
// var indexedSelect=ExerciseData.Students
// .Where(p=>p.Grade>60&&p.Grade<90)
// .OrderBy(p=>p.Name)
// .Select((p,ind)=>new{  p , Index=ind }.ToString());  //sequqnce enter to Select (index)
// Console.WriteLine("//////////////////");
// PrintNames(indexedSelect);

// //take & skip

// int size =ExerciseData.Students.Count;

// for(int i=0;i<size;i++)
// {
//     var batch=ExerciseData.Students
//     .Skip(i*3)
//     .Take(3);
//   PrintNames(batch);
//     Console.ReadLine();
 
// }

// var batch=ExerciseData.Students
// .TakeWhile(p=>p.Grade<90);
// PrintNames(batch);


// var batch2=ExerciseData.Students
// .FirstOrDefault(a=>a.Grade>90);//immediate execution
// Console.WriteLine(batch2);



//ElementAt(index) => returns the element at the specified index in a sequence. If the index is out of range, it throws an exception.
//ELementAt(^index) => returns the element at the specified index from the end of a sequence. If the index is out of range, it throws an exception.
//Min & MAx & Sum & Average 



// //Rang&intersect&union&distinct&except&concat

// var R=Enumerable.Range(1,10);
// var R1=Enumerable.Range(5,15);

// // R  = 1 2 3 4 5 6 7 8 9 10
// // R1 =         5 6 7 8 9 10 11 12 13 14 15 16 17 18 19

// var intersect=R.Intersect(R1);
// var union=R.Union(R1);
// var concat=R.Concat(R1);
// var distinct=R.Distinct();
// var except=R.Except(R1);

// PrintNames(intersect);
// Console.WriteLine("//////////////////");
// PrintNames(union);
// Console.WriteLine("//////////////////");
// PrintNames(concat);
// Console.WriteLine("//////////////////");
// PrintNames(distinct);
// Console.WriteLine("//////////////////");
// PrintNames(except);



// //Any & All  return True or False

// int[] numbers = { 1, 2, 3, 4, 5 };

// Console.WriteLine(numbers.Any(a=>a>3)); 
// Console.WriteLine(numbers.All(a=>a>3)); //false =>all nums must be >3

// Console.WriteLine(numbers.All(a=>a>=1 && a<=5)); 
// Console.WriteLine(numbers.Any()); //return true =>if the sequence contains any elements, otherwise false.





// //Zip Operator

// List<string> names = new List<string> { "Alice", "Bob", "Charlie" };
// List<int> ages = new List<int> { 25, 30, 35 , 40, 45 };

// var ziiped=names.Zip(ages,(n,a)=>$"({n}, {a})");//work on the Smaller sequence => names

// PrintNames(ziiped);




// //GroupBy


// var groupedStudents = ExerciseData.Students
//     .GroupBy(a=>a.City);
//     // .Select(a=>new{a.Key});
// //    PrintNames(groupedStudents);
// foreach(var p in groupedStudents){

//     Console.WriteLine(p.Key);
//     foreach(var s in p){
//         Console.WriteLine(s);
//     }
//     Console.WriteLine("//////////////////");
// }


// //Join

// //Inner join

// var InnerJoin=ExerciseData.Students.Join(CourseData.Courses,
// s=>s.Id,
// c=>c.StudentId,
// (s,c)=>new{s,c.Title});
// PrintNames(InnerJoin);



// //With Where
// Console.WriteLine("//////////////////");
// var InnerJoin2=ExerciseData.Students
// .Where(s=>s.City=="Cairo")
// .Join(CourseData.Courses,
// s=>s.Id,
// c=>c.StudentId,
// (s,c)=>new{s,c.Title});
// PrintNames(InnerJoin2);


// //With OrderBy

// Console.WriteLine("//////////////////");
// var InnerJoin3=ExerciseData.Students
// .Where(s=>s.City=="Minya")
// .Join(CourseData.Courses,
// s=>s.Id,
// c=>c.StudentId,
// (s,c)=>new{s.Name,c.Title})
// .OrderBy(s=>s.Name)
// .ThenBy(s=>s.Title);
// PrintNames(InnerJoin3);



// //with GroupBy
// Console.WriteLine("//////////////////");
// var InnerJoin4=ExerciseData.Students.Join(CourseData.Courses,
// s=>s.Id,
// c=>c.StudentId,
// (s,c)=>new{s,c.Title})
// .GroupBy(s=>s.s.Name);

// foreach(var p in InnerJoin4){

//     Console.WriteLine(p.Key);
//     foreach(var s in p){
//         Console.WriteLine(s);
//     }
//     Console.WriteLine("//////////////////");
// }



// //lift and right join =>GroupJoin


// Console.WriteLine("//////////////////");

// var leftjoin=ExerciseData.Students.GroupJoin(CourseData.Courses,
// s=>s.Id,
// c=>c.StudentId,
// (s, c) => new
// {
//     s.Name,
//     Cpurses=c.Select(c=>c.Title)
// });

// foreach(var p in leftjoin){

//     Console.WriteLine(p.Name);
//     foreach(var s in p.Cpurses){
//         Console.WriteLine(s);
//     }
//     Console.WriteLine("//////////////////");
// }

// Console.WriteLine("//////////////////");

// var rightjoin=CourseData.Courses.GroupJoin(ExerciseData.Students,
// c=>c.StudentId,
// s=>s.Id,
// (c, s) => new
// {
//     c.Title,
//     Students=s.Select(s=>s.Name)
// });

// foreach(var p in rightjoin){

//     Console.WriteLine(p.Title);
//     foreach(var s in p.Students){
//         Console.WriteLine(s);
//     }
//     Console.WriteLine("//////////////////");
// }