(function () {
  'use strict';

  var STORAGE_KEY = 'studentPortalSession';

  angular.module('studentApp').factory('authService', ['$http', '$window', 'API_URL',
    function ($http, $window, API_URL) {

      function readSession() {
        try { return JSON.parse($window.localStorage.getItem(STORAGE_KEY)); }
        catch (e) { return null; }
      }

      var service = {
        register: function (model) {
          return $http.post(API_URL + '/auth/register', model);
        },

        login: function (credentials) {
          return $http.post(API_URL + '/auth/login', credentials).then(function (response) {
            $window.localStorage.setItem(STORAGE_KEY, JSON.stringify(response.data));
            return response.data;
          });
        },

        logout: function () {
          $window.localStorage.removeItem(STORAGE_KEY);
        },

        getToken:   function () { var s = readSession(); return s ? s.token : null; },
        getRole:    function () { var s = readSession(); return s ? s.role  : null; },
        getName:    function () { var s = readSession(); return s ? s.name  : ''; },
        isLoggedIn: function () { return !!service.getToken(); },
        isTeacher:  function () { return service.getRole() === 'Teacher'; }
      };

      return service;
    }]);
})();
