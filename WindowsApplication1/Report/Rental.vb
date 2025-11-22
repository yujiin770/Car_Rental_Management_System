Public Class Rental
    ' --- Common fields ---
    Public Property RentalUUID As String
    Public Property CustomerID As String
    Public Property CarID As String
    Public Property RentStart As Date
    Public Property RentEnd As Date
    Public Property RatePerDay As Decimal
    Public Property Status As String
    Public Property DriverType As String
    Public Property DownPayment As Decimal
    Public Property EmployeeID As Integer
    Public Property TotalCost As Decimal
    Public Property TotalDays As Integer

    ' --- Returned rental specific fields ---
    Public Property BaseRental As Decimal
    Public Property LateFee As Decimal
    Public Property FuelRefillFee As Decimal
    Public Property DamageFee As Decimal
    Public Property Notes As String
    Public Property AmountPaid As Decimal
End Class
