<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebApplication3.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.2.1.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery-validate/1.19.3/jquery.validate.min.js"></script>
    <style>
        .input-group-text {
            width: 40px;
        }
        .form-container {
            border: 1px solid #ccc;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            padding: 20px;
            border-radius: 5px;
            position: relative;
        }
        .validation-summary {
            position: fixed;
            top: 10px;
            left: 50%;
            transform: translateX(-50%);
            z-index: 1000;
            transition: top 0.5s ease-in-out;
        }
        .validation-summary.show {
            top: 10px;
        }
        .logo-icon {
            position: absolute;
            top: -40px;
            left: 50%;
            transform: translateX(-50%);
            background-color: white;
            border-radius: 50%;
            padding: 10px;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="container mt-5 col-sm-4 mx-auto form-container">
        <div class="logo-icon">
            <img src="https://via.placeholder.com/50" alt="Logo" />
        </div>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger validation-summary" HeaderText="Please fix the following errors:" />
        <asp:PlaceHolder ID="PlaceHolder1" runat="server">
            <div class="form-group">
                <div class="input-group">
                    <div class="input-group-prepend">
                        <span class="input-group-text"><i class="fa fa-user"></i></span>
                    </div>
                    <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" required="required" placeholder="Username"></asp:TextBox>
                </div>
            </div>
            <div class="form-group">
                <div class="input-group">
                    <div class="input-group-prepend">
                        <span class="input-group-text"><i class="fa fa-lock"></i></span>
                    </div>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" required="required" placeholder="Password"></asp:TextBox>
                </div>
            </div>
            <div class="form-group">
                <div class="input-group">
                    <div class="input-group-prepend">
                        <span class="input-group-text"><i class="fa fa-store"></i></span>
                    </div>
                    <asp:TextBox ID="txtStoreCode" runat="server" CssClass="form-control" required="required" placeholder="Store Code"></asp:TextBox>
                </div>
            </div>
        </asp:PlaceHolder>
        <div class="form-group">
            <asp:Button ID="Button1" runat="server" Text="Login" CssClass="btn btn-primary btn-block" OnClick="Button1_Click" />
        </div>
    </form>
    <script>
        $(document).ready(function () {
            $("#form1").validate({
                invalidHandler: function(event, validator) {
                    $(".validation-summary").addClass("show");
                }
            });
        });
    </script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.11.0/umd/popper.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/js/bootstrap.min.js"></script>
    <script src="https://use.fontawesome.com/releases/v5.15.3/js/all.js"></script>
</body>
</html>
