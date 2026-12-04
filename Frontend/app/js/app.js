(function () {
  'use strict';

  angular.module('studentApp', ['ngRoute'])
    .constant('API_URL', '/api')

    .config(['$routeProvider', '$httpProvider', function ($routeProvider, $httpProvider) {
      $routeProvider
        .when('/login',    { templateUrl: 'views/login.html',    controller: 'LoginController',    controllerAs: 'vm' })
        .when('/register', { templateUrl: 'views/register.html', controller: 'RegisterController', controllerAs: 'vm' })
        .when('/courses',  { templateUrl: 'views/courses.html',  controller: 'CourseController',   controllerAs: 'vm', requiresAuth: true })
        .otherwise({ redirectTo: '/login' });

      // Every request passes through the interceptor, which attaches the JWT token
      $httpProvider.interceptors.push('authInterceptor');
    }])

    // Route guard: pages that need a login send anonymous visitors to the login page
    .run(['$rootScope', '$location', 'authService', function ($rootScope, $location, authService) {
      $rootScope.$on('$routeChangeStart', function (event, next) {
        var route = next && next.$$route;
        if (route && route.requiresAuth && !authService.isLoggedIn()) {
          $location.path('/login');
        }
      });
    }]);
})();
