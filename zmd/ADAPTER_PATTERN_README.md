┌─────────────────────────────────────────────────────────┐
│                 AccountController                        │
├─────────────────────────────────────────────────────────┤
│ - _userRepository: IUserRepository                      │
├─────────────────────────────────────────────────────────┤
│ + Login(model: LoginViewModel): IActionResult           │
│ + Register(model: RegisterViewModel): IActionResult     │
│ + Logout(): IActionResult                               │
└──────────────────┬──────────────────────────────────────┘
                   │ «uses»
                   │ Logger.Instance
                   ▼
┌─────────────────────────────────────────────────────────┐
│                      «sealed»                            │
│                       Logger                             │
├─────────────────────────────────────────────────────────┤
│ - _instance: Lazy<Logger> {static, readonly}            │
│ - _lock: object {static, readonly}                      │
│ - _logFilePath: string {readonly}                       │
│ - _logDirectory: string {readonly}                      │
├─────────────────────────────────────────────────────────┤
│ - Logger()                                              │
│ + Instance: Logger {static, get}                        │
│                                                         │
│ + LogInfo(message: string, source: string): void       │
│ + LogWarning(message: string, source: string): void    │
│ + LogError(message: string, source: string,            │
│            exception: Exception): void                  │
│ + LogDebug(message: string, source: string): void      │
│ + LogAuth(action: string, userId: string,              │
│           email: string, success: bool): void           │
│ + LogDatabase(operation: string, table: string,        │
│               details: string): void                    │
│ + LogUserAction(userId: string, userName: string,      │
│                 action: string, details: string): void  │
│ + GetTodayLogs(): string                               │
│ + GetLogsByDate(date: DateTime): string                │
│ + CleanOldLogs(daysToKeep: int): void                  │
│ + GetAllLogFiles(): string[]                           │
│                                                         │
│ - WriteLog(level: string, message: string,             │
│            source: string): void                        │
└──────────────────▲──────────────────────────────────────┘
                   │ «uses»
                   │ Logger.Instance
                   │
        ┌──────────┴───────────┬─────────────────────┐
        │                      │                      │
┌───────┴────────┐  ┌─────────┴────────┐  ┌─────────┴────────┐
│ AdminController│  │CustomerController│  │  BookingController│
├────────────────┤  ├──────────────────┤  ├──────────────────┤
│ + Index()      │  │ + Index()        │  │ + Create()       │
│ + ManageUsers()│  │ + Profile()      │  │ + Confirm()      │
│ + ManageRooms()│  │ + MyBookings()   │  │ + Cancel()       │
└────────────────┘  └──────────────────┘  └──────────────────┘
        │                      │                      │
        │ «uses»               │ «uses»               │ «uses»
        │ Logger.Instance      │ Logger.Instance      │ Logger.Instance
        └──────────────────────┴──────────────────────┘

┌─────────────────────────────────────────────────────────┐
│              UserRepository                              │
├─────────────────────────────────────────────────────────┤
│ - _connectionString: string                             │
├─────────────────────────────────────────────────────────┤
│ + GetUserByEmail(email: string): User                   │
│ + UserExists(email: string): bool                       │
│ + CreateUser(user: User): bool                          │
│ + UpdateUser(user: User): bool                          │
│ + DeleteUser(userId: int): bool                         │
└──────────────────┬──────────────────────────────────────┘
                   │ «uses»
                   │ Logger.Instance
                   ▼
        ┌──────────────────────────┐
        │  RoomRepository          │
        ├──────────────────────────┤
        │ + GetAllRooms()          │
        │ + GetRoomById()          │
        │ + CreateRoom()           │
        │ + UpdateRoom()           │
        │ + DeleteRoom()           │
        └──────────┬───────────────┘
                   │ «uses»
                   │ Logger.Instance
                   │
        ┌──────────▼───────────────┐
        │  BookingRepository       │
        ├──────────────────────────┤
        │ + CreateBooking()        │
        │ + GetBookingsByUser()    │
        │ + CancelBooking()        │
        │ + UpdateBookingStatus()  │
        └──────────────────────────┘