describe('courses.html role-based visibility (rendered DOM)', function () {
  var $compile, $rootScope, template;

  // Read the real courses.html once (Karma serves it under /base/)
  beforeAll(function () {
    var xhr = new XMLHttpRequest();
    xhr.open('GET', '/base/app/views/courses.html', false);
    xhr.send();
    template = xhr.responseText;
  });

  beforeEach(module('studentApp'));

  beforeEach(inject(function (_$compile_, _$rootScope_, $httpBackend) {
    $compile = _$compile_;
    $rootScope = _$rootScope_;
    $httpBackend.whenGET(/\.html$/).respond(200, '');
  }));

  function render(isTeacher) {
    var scope = $rootScope.$new();
    scope.vm = {
      isTeacher: isTeacher, loading: false, error: '', message: '', editingId: null,
      form: { title: '', description: '', credits: 3 },
      courses: [{ courseId: 1, title: 'Maths', description: 'Basics', credits: 4, createdByName: 'Tina' }]
    };
    var element = $compile('<div>' + template + '</div>')(scope);
    scope.$digest();
    return element[0];
  }

  it('Teacher sees the Add form and the Edit and Delete buttons', function () {
    var text = render(true).textContent;
    expect(text).toContain('Add a course');
    expect(text).toContain('Edit');
    expect(text).toContain('Delete');
  });

  it('Student sees a read-only notice and no Edit, Delete or Add controls', function () {
    var el = render(false);
    expect(el.textContent).toContain('read-only');
    expect(el.textContent).not.toContain('Edit');
    expect(el.textContent).not.toContain('Delete');
    expect(el.textContent).not.toContain('Add a course');
  });
});