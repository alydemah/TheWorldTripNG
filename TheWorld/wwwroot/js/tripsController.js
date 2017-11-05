// tripsController.js

(function () {

    "use strict";

    angular.module("app-trips")
        .controller("tripsController", tripsController);

    function tripsController($http) {

        var vm = this;

        vm.trips = [];
        vm.newTrip = {};
        vm.errorMessage = "";
        vm.isBusy = true;
        vm.currentTrip = null;
        vm.newStop = {};
        vm.stopErrorMessage = "";

        // get trips on load
        $http.get("/api/trips")
            .then(function (response) {
                // success
                angular.copy(response.data, vm.trips);
            }, function (error) {
                // failure
                vm.errorMessage = "Failed to load trips: " + error;
            })
            .finally(function () {
                vm.isBusy = false;
            });

        vm.addTrip = function () {
            vm.isBusy = true;
            vm.errorMessage = "";

            $http.post("/api/trips", vm.newTrip)
                .then(function (response) {
                    // sucess!!
                    vm.trips.push(response.data);
                    vm.newTrip = {};
                }, function (error) {
                    //failure
                    vm.errorMessage = "Failed to save new trip";
                })
                .finally(function () {
                    vm.isBusy = false;
                });
        };

        vm.showStops = function (trip) {
            vm.currentTrip = trip;
            vm.newStop = {};
            vm.stopErrorMessage = "";
        };

        vm.addStop = function () {
            vm.stopErrorMessage = "";

            // set the order based on existing stops count
            vm.newStop.order = vm.currentTrip.stops.length;

            $http.post("/api/trips/" + vm.currentTrip.name + "/stops", vm.newStop)
                .then(function (response) {
                    vm.currentTrip.stops.push(response.data);
                    vm.newStop = {};
                }, function (error) {
                    vm.stopErrorMessage = "Failed to add new stop";
                });
        };

    }

})();
