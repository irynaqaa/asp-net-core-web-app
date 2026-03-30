$(document).ready(function() {
    $('#registrationForm').on('submit', function(event) {
        event.preventDefault();

        // Sanitize user input
        var email = $('#email').val().trim();

        // Check for empty or invalid input
        if (!email) {
            alert('Please enter a valid email.');
            return;
        }

        // Show loading state
        $('#loading').show();

        $.ajax({
            type: 'POST',
            url: '/User/Register',
            data: { email: email },
            success: function(response) {
                // Redirect to home on success
                window.location.href = '/home';
            },
            error: function(xhr, status, error) {
                // Display error message
                $('#loading').hide();
                alert(xhr.responseText || 'An error occurred. Please try again.');
            },
            complete: function() {
                // Hide loading state
                $('#loading').hide();
            }
        });
    });
});
