Imports System.Web.SessionState
Imports System.Web.Http
Imports System.Web.Routing
Imports System.Web.Optimization

Public Class Global_asax
    Inherits System.Web.HttpApplication

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        'RouteTable.Routes.MapHttpRoute(name:="API_ProductionPlan", routeTemplate:="api/{controller}/{id}", defaults:=New With {
        '    Key .controller = "API_ProductionPlan",
        '    Key .id = System.Web.Http.RouteParameter.[Optional],
        '    Key .action = "GetValues"}) 
        'RouteTable.Routes.MapHttpRoute(name:="APIDefault", routeTemplate:="api/{controller}/{action}/{id}", defaults:=New With {
        '    Key .id = RouteParameter.Optional})
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the session is started
    End Sub

    Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires at the beginning of each request 
        Dim fullOrigionalpath As String = Request.Url.ToString()
        Dim sElements As String() = fullOrigionalpath.Split("/"c)
        Dim sFilePath As String() = sElements(sElements.Length - 1).Split("."c)

        If Not fullOrigionalpath.Contains(".aspx") AndAlso sFilePath.Length = 1 Then
            If Not String.IsNullOrEmpty(sFilePath(0).Trim()) Then
                Context.RewritePath(sFilePath(0) + ".aspx")
            End If
        End If

    End Sub

    Sub Application_AuthenticateRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires upon attempting to authenticate the use
    End Sub

    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when an error occurs
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the session ends
    End Sub

    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the application ends
    End Sub

End Class