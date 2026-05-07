# WpfGradesCenter

## C# wpf app that allows students and teacher to view and write grades
Inspired by the old websinu web app, and significantly better and more transparent while keeping privacy. Main features:
- View grades, including description and date, as well as weight
- Automatic final grade calculation
- Kernel Density Estimation with rectangular kernel (aka sliding histogram) for anonymously viewing the distribution of all grades among students
- Easy to add and edit grades - for teachers (partial grades: lab exam, course exam, activity points)

## How to use? 
In a real implementation, an external database for users exists and each user knows (from an external source) their login creditentials. That is out of the scope of this project, which uses as a replacement some seeded data (in memory). The app prints the creditentials of a few students and teachers to the output console - use those. From there on, it's intuitive. Students can only view their grades (accross subjects) and the distribution of grades as well as where they sit relative to their peers. Teachers can view, update and delete their students' grades. 

## From a developer point of view
As this is a homework, here are some details regarding the implementation and the architecture that might be of interest for the lab assistant:
- Used the classic MVVM architecture and respects SOLID principles.
- The backend part is not serious: the repository interface is implemented with an in memory placeholder. As I said, a real app would use an external database. However, it is architecturaly sound and it would be easy to swap the current implementation.
- It more than meets the homework requirements (in my opinion), as I work on a team project where we use wpf, and this was a great opportunity to get familiar with the framework.
