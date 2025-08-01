@order
Feature: Order Creation Module
    As a user
    I want to be able to create orders for customers
    So that I can process dry cleaning and laundry services

    Background:
        Given the user is on the login page
        When the user enters the test email from environment variable
        And enters the test password from environment variable
        And enters the store code from environment variable
        And clicks the login button
        Then the user should be redirected to the dashboard

    @positive @smoke @order_per_piece
    Scenario: Create a Per Piece Order with Valid Details
        When the user selects dropdown and choose "Mobile"
        And Search for "9810755331"
        And clicks on the top result
        Then the user should be redirected to the customer details screen
        When clicks on "Create Order Per Pieces"
        Then the user should be redirected to the Order Screen
        When choose any garment visible
        And clicks on "Add to Order"
        And clicks on "Close"
        Then the user should be redirected to the Booking Screen
        When clicks on "Save Order"
        Then the user should see a Package Details pop-up
        When clicks on "Skip"
        Then the user should be redirected to the Invoice Screen

    @positive @smoke @order_per_weight
    Scenario: Create a Per Weight Order with Valid Details
        When the user selects dropdown and choose "Mobile"
        And Search for "9810755331"
        And clicks on the top result
        Then the user should be redirected to the customer details screen
        When clicks on "Create Order Per Weight"
        Then the user should be redirected to the per weight Booking Screen
        When clicks on "Garment Details"
        Then the user should be redirected to the Garment Screen
        When double click on the garment
        And clicks on "Continue"
        Then the user should be redirected to the per weight Booking Screen
        When clicks on "Add To Cart"
        And clicks on "Checkout"
        And clicks on per Weight "Save Order"
        Then the user should see a Package Details pop-up
        When clicks on "Skip"
        Then the user should be redirected to the Invoice Screen 