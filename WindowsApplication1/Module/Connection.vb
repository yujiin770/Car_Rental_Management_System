Imports System.Data.SqlClient

Module Connection
    Public Connect As SqlConnection
    Public Parameters As New List(Of SqlParameter)
    Public Data As DataSet
    Public Datacount As Integer

    Public Sub Open()
        If Connect Is Nothing Then
            Connect = New SqlConnection(connString)
        End If
        If Connect.State = ConnectionState.Closed Then
            Connect.Open()
        End If
    End Sub

    Public Sub Close()
        If Connect IsNot Nothing AndAlso Connect.State = ConnectionState.Open Then
            Connect.Close()
        End If
    End Sub

    ' Accept any type of value (String, Integer, Byte(), etc.)
    Public Sub AddParam(ByVal Key As String, ByVal value As Object)
        Parameters.Add(New SqlParameter(Key, value))
    End Sub

    Public Function Insert(ByVal insertQuery As String) As Boolean
        Try
            Open()
            Using command As New SqlCommand(insertQuery, Connect)
                If Parameters.Count > 0 Then
                    command.Parameters.AddRange(Parameters.ToArray())
                    Parameters.Clear()
                End If
                Datacount = command.ExecuteNonQuery()
            End Using
            Return Datacount > 0
        Catch ex As Exception
            MsgBox("Insert Error: " & ex.Message)
            Return False
        Finally
            Close()
        End Try
    End Function

    Public Function Update(ByVal updateQuery As String) As Boolean
        Try
            Open()
            Using command As New SqlCommand(updateQuery, Connect)
                If Parameters.Count > 0 Then
                    command.Parameters.AddRange(Parameters.ToArray())
                    Parameters.Clear()
                End If
                Datacount = command.ExecuteNonQuery()
            End Using
            Return Datacount > 0
        Catch ex As Exception
            MsgBox("Update Error: " & ex.Message)
            Return False
        Finally
            Close()
        End Try
    End Function

    Public Function Delete(ByVal deleteQuery As String) As Boolean
        Try
            Open()
            Using command As New SqlCommand(deleteQuery, Connect)
                If Parameters.Count > 0 Then
                    command.Parameters.AddRange(Parameters.ToArray())
                    Parameters.Clear()
                End If
                Datacount = command.ExecuteNonQuery()
            End Using
            Return Datacount > 0
        Catch ex As Exception
            MsgBox("Delete Error: " & ex.Message)
            Return False
        Finally
            Close()
        End Try
    End Function

    Public Function GetDataTable(ByVal selectQuery As String) As DataTable
        Dim dt As New DataTable()
        Try
            Open()
            Using command As New SqlCommand(selectQuery, Connect)
                If Parameters.Count > 0 Then
                    command.Parameters.AddRange(Parameters.ToArray())
                    Parameters.Clear()
                End If
                Using da As New SqlDataAdapter(command)
                    da.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Select Error: " & ex.Message)
        Finally
            Close()
        End Try
        Return dt
    End Function
End Module
