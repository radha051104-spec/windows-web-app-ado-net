(function () {
  'use strict';

  // Adds "Authorization: Bearer <token>" to every request; a 401 while logged in ends the session
  angular.module('studentApp').factory('authInterceptor', ['$q', '$injector', '$location',
    function ($q, $injector, $location) {
      return {
        request: function (config) {
          var auth = $injector.get('authService');   // looked up lazily to avoid a circular dependency with $http
          var token = auth.getToken();
          if (token) {
            config.headers = config.headers || {};
            config.headers.Authorization = 'Bearer ' + token;
          }
          return config;
        },

        responseError: function (rejection) {
          var auth = $injector.get('authService');
          if (rejection.status === 401 && auth.isLoggedIn()) {
            auth.logout();
            $location.path('/login');
          }
          return $q.reject(rejection);
        }
      };
    }]);
})();
