// auth.js

// Function to check authentication status
function checkAuth() {
    $.ajax({
        url: '/path/to/CheckAuth',
        method: 'GET',
        success: function(response) {
            // Update UI with user session data
            if (response.isAuthenticated) {
                $('#userGreeting').text(`Welcome, ${response.userName}`);
            } else {
                $('#userGreeting').text('Please log in.');
            }
        },
        error: function() {
            console.error('Error checking authentication status.');
            $('#userGreeting').text('Authentication check failed.');
        }
    });
}

// Function to sign out
function signOut() {
    $.ajax({
        url: '/path/to/SignOut',
        method: 'POST',
        success: function() {
            window.location.href = '/'; // Redirect to home page
        },
        error: function() {
            console.error('Error during sign-out.');
            alert('Sign-out failed.');
        }
    });
}

// Function to handle form submission
$(document).ready(function() {
    $('#authForm').on('submit', function(event) {
        event.preventDefault(); // Prevent full page reload
        $('#loadingIndicator').show(); // Show loading state

        $.ajax({
            url: '/path/to/Submit',
            method: 'POST',
            data: $(this).serialize(),
            success: function(response) {
                window.location.href = response.redirectUrl; // Redirect user
            },
            error: function() {
                $('#loadingIndicator').hide(); // Hide loading state
                alert('Submission failed. Please try again.');
            }
        });
    });
});

// Function to switch user credentials for quick login
function switchUser(username, password) {
    $('#username').val(username);
    $('#password').val(password);
}
