# JsonExample — C# JSON & Inheritance Tasks

## Version History

### v1.0 — Task 1: JSON file, XML reader, add entries
- Created `users.json` manually with 2 user entries
- Added XML reader using `XmlDocument` to read `users.xml`
- Added a new `User` entry programmatically and saved back to JSON

### v2.0 — Task 2: Deserialize all entries with a loop
- Deserialized the full JSON array into `List<User>`
- Looped through all entries using both `for` and `foreach`
- Displayed each user's data in the console

### v3.0 — Task 3: Inheritance — specialized user types
- Created base `User` class with virtual `DisplayInfo()` method
- Extended into `AdminUser` (adds Department, AccessLevel)
- Extended into `RegularUser` (adds SubscriptionPlan)
- Demonstrated polymorphism using `List<User>`

### v4.0 — Task 4: user_types.json — create, deserialize, output
- Created `user_types.json` manually with mixed user types
- Parsed JSON and deserialized into correct subclass based on `UserType` field
- Output all users using overridden `DisplayInfo()` methods
