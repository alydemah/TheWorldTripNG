// Write your Javascript code.

// site.js - global javascript for TheWorld

$(document).ready(function () {

    // highlight active nav link based on current url
    var url = window.location.pathname;
    $(".navbar-nav li a").each(function () {
        var href = $(this).attr("href");
        if (url === href) {
            $(this).closest("li").addClass("active");
        }
    });

    // smooth scroll for anchor links (not really needed but cool)
    $("a[href^='#']").on("click", function (e) {
        e.preventDefault();
        var target = $(this.getAttribute("href"));
        if (target.length) {
            $("html, body").stop().animate({
                scrollTop: target.offset().top - 70
            }, 500);
        }
    });

    //console.log("site.js loaded"); // uncomment for debugging

});
