(function () {
  'use strict';

  angular.module('studentApp').factory('courseService', ['$http', 'API_URL', function ($http, API_URL) {
    var url = API_URL + '/courses';

    return {
      getAll: function ()          { return $http.get(url); },
      getById: function (id)       { return $http.get(url + '/' + id); },
      create: function (course)    { return $http.post(url, course); },
      update: function (id, course){ return $http.put(url + '/' + id, course); },
      remove: function (id)        { return $http.delete(url + '/' + id); }
    };
  }]);
})();
