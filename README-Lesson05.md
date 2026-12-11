# Lesson 05 changes (paths match your solution)

NEW:      src/CampusEvents/ViewModels/EventInputModel.cs
          src/CampusEvents/Views/Events/{Manage,Create,Edit}.cshtml
          tests/CampusEvents.Tests/OrganizerEventHttpTests.cs
          docs/lesson-05-traceability.md
REPLACE:  src/CampusEvents/Controllers/EventsController.cs
          tests/CampusEvents.Tests/EventsControllerTests.cs
MERGE:    src/CampusEvents/wwwroot/css/site.lesson05.append.css -> append to wwwroot/css/site.css
          src/CampusEvents/Views/Shared/_Layout.lesson05.snippet.cshtml -> after the "Participant Area" <li> in _Layout.cshtml
(delete the two .lesson05.* helper files after merging)
