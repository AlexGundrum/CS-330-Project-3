// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


$(document).ready(function() {
    if ($('#moviesTable').length) {
        $('#moviesTable').DataTable({
            "responsive": true,
            "pageLength": 10,
            "order": [[0, "asc"]],
            "language": {
                "search": "Search movies:",
                "lengthMenu": "Show _MENU_ movies per page",
                "info": "Showing _START_ to _END_ of _TOTAL_ movies",
                "infoEmpty": "No movies found",
                "infoFiltered": "(filtered from _MAX_ total movies)"
            }
        });
    }

    


    if ($('#actorsTable').length) {
        $('#actorsTable').DataTable({
            "responsive": true,
            "pageLength": 10,
            "order": [[0, "asc"]],
            "language": {
                "search": "Search actors:",
                "lengthMenu": "Show _MENU_ actors per page",
                "info": "Showing _START_ to _END_ of _TOTAL_ actors",
                "infoEmpty": "No actors found",
                "infoFiltered": "(filtered from _MAX_ total actors)"
            }
        });
    }

    
    if ($('#relationshipsTable').length) {
        $('#relationshipsTable').DataTable({
            "responsive": true,
            "pageLength": 10,
            "order": [[0, "asc"]],
            "language": {
                "search": "Search relationships:",
                "lengthMenu": "Show _MENU_ relationships per page",
                "info": "Showing _START_ to _END_ of _TOTAL_ relationships",
                "infoEmpty": "No relationships found",
                "infoFiltered": "(filtered from _MAX_ total relationships)"
            }
        });
    }

    

    if ($('#reviewsTable').length) {
        $('#reviewsTable').DataTable({
            "responsive": true,
            "pageLength": 5,
            "order": [[1, "desc"]],
            "language": {
                "search": "Search reviews:",
                "lengthMenu": "Show _MENU_ reviews per page",
                "info": "Showing _START_ to _END_ of _TOTAL_ reviews",
                "infoEmpty": "No reviews found",
                "infoFiltered": "(filtered from _MAX_ total reviews)"
            }
        });
    }


    // Initialize DataTables for tweets table
    if ($('#tweetsTable').length) {
        $('#tweetsTable').DataTable({
            "responsive": true,
            "pageLength": 10,
            "order": [[1, "desc"]],
            "language": {
                "search": "Search tweets:",
                "lengthMenu": "Show _MENU_ tweets per page",
                "info": "Showing _START_ to _END_ of _TOTAL_ tweets",
                "infoEmpty": "No tweets found",
                "infoFiltered": "(filtered from _MAX_ total tweets)"
            }
        });
    }
});


function addSentimentStyling() {
    $('.sentiment-positive').addClass('sentiment-positive');
    $('.sentiment-negative').addClass('sentiment-negative');
    $('.sentiment-neutral').addClass('sentiment-neutral');
}


$(document).ready(function() {
    addSentimentStyling();
});