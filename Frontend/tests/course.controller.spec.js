describe('CourseController (role-based UI and API handling)', function () {
  var $controller, $rootScope, $q, $httpBackend;

  beforeEach(module('studentApp'));

  beforeEach(inject(function (_$controller_, _$rootScope_, _$q_, _$httpBackend_) {
    $controller = _$controller_;
    $rootScope = _$rootScope_;
    $q = _$q_;
    $httpBackend = _$httpBackend_;
    $httpBackend.whenGET(/\.html$/).respond(200, '');
  }));

  function createController(role, courseServiceFake) {
    return $controller('CourseController', {
      authService: { isTeacher: function () { return role === 'Teacher'; } },
      courseService: courseServiceFake
    });
  }

  it('shows teacher controls (isTeacher = true) for a Teacher', function () {
    var ctrl = createController('Teacher', { getAll: function () { return $q.resolve({ data: [] }); } });
    $rootScope.$digest();

    expect(ctrl.isTeacher).toBe(true);
  });

  it('hides teacher controls (isTeacher = false) for a Student', function () {
    var ctrl = createController('Student', { getAll: function () { return $q.resolve({ data: [] }); } });
    $rootScope.$digest();

    expect(ctrl.isTeacher).toBe(false);
  });

  it('loads courses from a successful API response', function () {
    var ctrl = createController('Student', {
      getAll: function () { return $q.resolve({ data: [{ courseId: 1, title: 'Maths' }] }); }
    });
    $rootScope.$digest();

    expect(ctrl.courses.length).toBe(1);
    expect(ctrl.error).toBe('');
    expect(ctrl.loading).toBe(false);
  });

  it('shows the API error message when loading fails', function () {
    var ctrl = createController('Teacher', {
      getAll: function () { return $q.reject({ status: 500, data: { message: 'A database error occurred.' } }); }
    });
    $rootScope.$digest();

    expect(ctrl.courses.length).toBe(0);
    expect(ctrl.error).toBe('A database error occurred.');
  });

  it('shows a fallback message when the error has no body', function () {
    var ctrl = createController('Teacher', {
      getAll: function () { return $q.reject({ status: 0, data: null }); }
    });
    $rootScope.$digest();

    expect(ctrl.error).toBe('Could not load courses.');
  });

  it('reloads the list after a teacher saves a new course', function () {
    var calls = 0;
    var ctrl = createController('Teacher', {
      getAll: function () { calls++; return $q.resolve({ data: [] }); },
      create: function () { return $q.resolve({ data: { courseId: 5 } }); }
    });
    $rootScope.$digest();

    ctrl.form = { title: 'Biology', description: '', credits: 3 };
    ctrl.save();
    $rootScope.$digest();

    expect(ctrl.message).toBe('Course added.');
    expect(calls).toBe(2);   // initial load + reload after save
  });
});
