describe('courseService (HTTP calls mocked with $httpBackend)', function () {
  var courseService, $httpBackend;

  beforeEach(module('studentApp'));

  beforeEach(inject(function (_courseService_, _$httpBackend_) {
    courseService = _courseService_;
    $httpBackend = _$httpBackend_;
    $httpBackend.whenGET(/\.html$/).respond(200, '');
    window.localStorage.clear();
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    window.localStorage.clear();
  });

  it('getAll returns the list on a successful API response', function () {
    $httpBackend.expectGET('/api/courses').respond(200, [
      { courseId: 1, title: 'Maths', credits: 4 },
      { courseId: 2, title: 'Physics', credits: 3 }
    ]);

    var courses;
    courseService.getAll().then(function (response) { courses = response.data; });
    $httpBackend.flush();

    expect(courses.length).toBe(2);
    expect(courses[0].title).toBe('Maths');
  });

  it('getAll rejects when the API fails with 500', function () {
    $httpBackend.expectGET('/api/courses').respond(500, { message: 'A database error occurred.' });

    var error;
    courseService.getAll().catch(function (response) { error = response; });
    $httpBackend.flush();

    expect(error.status).toBe(500);
    expect(error.data.message).toBe('A database error occurred.');
  });

  it('create posts the course to the API', function () {
    var course = { title: 'Chemistry', description: 'Basics', credits: 3 };
    $httpBackend.expectPOST('/api/courses', course).respond(201, { courseId: 9, title: 'Chemistry' });

    var created;
    courseService.create(course).then(function (response) { created = response.data; });
    $httpBackend.flush();

    expect(created.courseId).toBe(9);
  });

  it('remove sends DELETE to the course URL', function () {
    $httpBackend.expectDELETE('/api/courses/4').respond(204);

    courseService.remove(4);
    $httpBackend.flush();
  });
});
