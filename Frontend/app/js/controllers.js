(function () {
  'use strict';

  var app = angular.module('studentApp');

  // ---------- Navbar ----------
  app.controller('NavController', ['$location', 'authService', function ($location, authService) {
    var vm = this;
    vm.isLoggedIn = authService.isLoggedIn;
    vm.name = authService.getName;
    vm.role = authService.getRole;
    vm.logout = function () {
      authService.logout();
      $location.path('/login');
    };
  }]);

  // ---------- Login ----------
  app.controller('LoginController', ['$location', 'authService', 'apiError',
    function ($location, authService, apiError) {
      var vm = this;
      vm.credentials = { email: '', password: '' };
      vm.error = '';
      vm.busy = false;

      vm.login = function () {
        vm.error = '';
        vm.busy = true;
        return authService.login(vm.credentials)
          .then(function () { $location.path('/courses'); })
          .catch(function (response) { vm.error = apiError.message(response, 'Login failed. Please try again.'); })
          .finally(function () { vm.busy = false; });
      };
    }]);

  // ---------- Register ----------
  app.controller('RegisterController', ['$location', '$timeout', 'authService', 'apiError',
    function ($location, $timeout, authService, apiError) {
      var vm = this;
      vm.model = { name: '', dateOfBirth: null, designation: 'Student', email: '', password: '' };
      vm.error = '';
      vm.success = '';
      vm.busy = false;

      function toDateString(d) {
        if (!(d instanceof Date)) { return d; }
        var month = ('0' + (d.getMonth() + 1)).slice(-2);
        var day = ('0' + d.getDate()).slice(-2);
        return d.getFullYear() + '-' + month + '-' + day;
      }

      vm.register = function () {
        vm.error = '';
        vm.success = '';
        vm.busy = true;
        var payload = angular.extend({}, vm.model, { dateOfBirth: toDateString(vm.model.dateOfBirth) });

        return authService.register(payload)
          .then(function () {
            vm.success = 'Registration successful. Redirecting to login...';
            $timeout(function () { $location.path('/login'); }, 1200);
          })
          .catch(function (response) { vm.error = apiError.message(response, 'Registration failed. Please try again.'); })
          .finally(function () { vm.busy = false; });
      };
    }]);

  // ---------- Courses (role-based UI) ----------
  app.controller('CourseController', ['courseService', 'authService', 'apiError',
    function (courseService, authService, apiError) {
      var vm = this;

      vm.isTeacher = authService.isTeacher();   // Students: read-only. Teachers: full CRUD controls.
      vm.courses = [];
      vm.loading = false;
      vm.error = '';
      vm.message = '';
      vm.editingId = null;
      vm.form = emptyForm();

      function emptyForm() { return { title: '', description: '', credits: 3 }; }

      vm.load = function () {
        vm.loading = true;
        vm.error = '';
        return courseService.getAll()
          .then(function (response) { vm.courses = response.data; })
          .catch(function (response) { vm.error = apiError.message(response, 'Could not load courses.'); })
          .finally(function () { vm.loading = false; });
      };

      vm.startEdit = function (course) {
        vm.editingId = course.courseId;
        vm.form = { title: course.title, description: course.description, credits: course.credits };
        vm.message = '';
      };

      vm.cancelEdit = function () {
        vm.editingId = null;
        vm.form = emptyForm();
      };

      vm.save = function () {
        vm.error = '';
        vm.message = '';
        var editing = vm.editingId !== null;
        var request = editing
          ? courseService.update(vm.editingId, vm.form)
          : courseService.create(vm.form);

        return request
          .then(function () {
            vm.message = editing ? 'Course updated.' : 'Course added.';
            vm.cancelEdit();
            return vm.load();
          })
          .catch(function (response) { vm.error = apiError.message(response, 'Could not save the course.'); });
      };

      vm.remove = function (course) {
        vm.error = '';
        vm.message = '';
        return courseService.remove(course.courseId)
          .then(function () {
            vm.message = 'Course deleted.';
            return vm.load();
          })
          .catch(function (response) { vm.error = apiError.message(response, 'Could not delete the course.'); });
      };

      vm.load();
    }]);
})();
