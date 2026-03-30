// site.js

// Function to handle sign out process
function handleSignOut() {
    // Make an AJAX call to sign out
    $.ajax({
        url: '/SignOut/SignOut',
        method: 'POST',
        success: function() {
            // Reload the current page and redirect to home
            window.location.href = '/';
        },
        error: function() {
            // Display an error message
            alert('Sign out failed. Please try again.');
        }
    });
}

// Event listener for sign out button
$(document).ready(function() {
    $('#signOutButton').on('click', function(event) {
        event.preventDefault();
        // Trigger sign out and ensure it completes within 2 seconds
        setTimeout(function() {
            handleSignOut();
        }, 2000);
    });
});

// Listen for the 'signout' event on the event bus
EventBus.on('signout', function() {
    handleSignOut();
});
