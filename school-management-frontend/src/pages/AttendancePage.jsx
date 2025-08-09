import { useState, useEffect } from 'react';
import { CalendarIcon, CheckIcon, XMarkIcon, UsersIcon } from '@heroicons/react/24/outline';
import { studentsAPI, classesAPI, attendanceAPI } from '../services/api';

const AttendancePage = () => {
  const [classes, setClasses] = useState([]);
  const [students, setStudents] = useState([]);
  const [selectedClass, setSelectedClass] = useState('');
  const [selectedDate, setSelectedDate] = useState(new Date().toISOString().split('T')[0]);
  const [attendance, setAttendance] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  useEffect(() => {
    fetchClasses();
  }, []);

  useEffect(() => {
    if (selectedClass) {
      fetchStudentsByClass(selectedClass);
    }
  }, [selectedClass]);

  const fetchClasses = async () => {
    try {
      const response = await classesAPI.getAll();
      setClasses(response.data);
    } catch (err) {
      setError('Failed to load classes');
    }
  };

  const fetchStudentsByClass = async (classId) => {
    try {
      const response = await studentsAPI.getByClass(classId);
      const studentsData = response.data;
      
      // Initialize attendance for each student
      const attendanceData = studentsData.map(student => ({
        studentId: student.id,
        studentName: student.name,
        rollNumber: student.rollNumber,
        status: 0, // 0 = Present, 1 = Absent
        remarks: ''
      }));
      
      setStudents(studentsData);
      setAttendance(attendanceData);
    } catch (err) {
      setError('Failed to load students');
    }
  };

  const handleAttendanceChange = (studentId, status) => {
    setAttendance(prev => 
      prev.map(item => 
        item.studentId === studentId 
          ? { ...item, status } 
          : item
      )
    );
  };

  const handleRemarksChange = (studentId, remarks) => {
    setAttendance(prev => 
      prev.map(item => 
        item.studentId === studentId 
          ? { ...item, remarks } 
          : item
      )
    );
  };

  const handleSubmit = async () => {
    if (!selectedClass) {
      setError('Please select a class');
      return;
    }

    try {
      setLoading(true);
      setError('');
      setSuccess('');

      const attendanceData = {
        classId: parseInt(selectedClass),
        date: selectedDate,
        students: attendance
      };

      await attendanceAPI.mark(attendanceData);
      setSuccess('Attendance marked successfully!');
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to mark attendance');
    } finally {
      setLoading(false);
    }
  };

  const markAllPresent = () => {
    setAttendance(prev => 
      prev.map(item => ({ ...item, status: 0 }))
    );
  };

  const markAllAbsent = () => {
    setAttendance(prev => 
      prev.map(item => ({ ...item, status: 1 }))
    );
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-gray-900 dark:text-white">Mark Attendance</h1>
        <p className="text-gray-600 dark:text-gray-400">Mark student attendance for your class</p>
      </div>

      {/* Error/Success messages */}
      {error && (
        <div className="bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 rounded-md p-4">
          <p className="text-sm text-red-600 dark:text-red-400">{error}</p>
        </div>
      )}

      {success && (
        <div className="bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 rounded-md p-4">
          <p className="text-sm text-green-600 dark:text-green-400">{success}</p>
        </div>
      )}

      {/* Filters */}
      <div className="card p-6">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">
              Select Class
            </label>
            <select
              value={selectedClass}
              onChange={(e) => setSelectedClass(e.target.value)}
              className="input"
            >
              <option value="">Choose a class</option>
              {classes.map((classItem) => (
                <option key={classItem.id} value={classItem.id}>
                  {classItem.name} ({classItem.section})
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">
              Date
            </label>
            <div className="relative">
              <CalendarIcon className="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400" />
              <input
                type="date"
                value={selectedDate}
                onChange={(e) => setSelectedDate(e.target.value)}
                className="input pl-10"
              />
            </div>
          </div>
        </div>
      </div>

      {/* Attendance List */}
      {selectedClass && students.length > 0 && (
        <div className="card p-6">
          <div className="flex items-center justify-between mb-6">
            <h3 className="text-lg font-semibold text-gray-900 dark:text-white">
              Student Attendance
            </h3>
            <div className="flex space-x-2">
              <button
                onClick={markAllPresent}
                className="btn btn-secondary text-sm"
              >
                Mark All Present
              </button>
              <button
                onClick={markAllAbsent}
                className="btn btn-secondary text-sm"
              >
                Mark All Absent
              </button>
            </div>
          </div>

          <div className="space-y-4">
            {attendance.map((item) => (
              <div key={item.studentId} className="flex items-center justify-between p-4 border border-gray-200 dark:border-gray-700 rounded-lg">
                <div className="flex-1">
                  <h4 className="font-medium text-gray-900 dark:text-white">
                    {item.studentName}
                  </h4>
                  <p className="text-sm text-gray-500 dark:text-gray-400">
                    Roll No: {item.rollNumber}
                  </p>
                </div>

                <div className="flex items-center space-x-4">
                  {/* Attendance Status */}
                  <div className="flex items-center space-x-2">
                    <button
                      onClick={() => handleAttendanceChange(item.studentId, 0)}
                      className={`p-2 rounded-lg border-2 transition-colors ${
                        item.status === 0
                          ? 'border-green-500 bg-green-50 dark:bg-green-900/20'
                          : 'border-gray-300 dark:border-gray-600 hover:border-green-300'
                      }`}
                      title="Present"
                    >
                      <CheckIcon className={`w-5 h-5 ${
                        item.status === 0 ? 'text-green-600 dark:text-green-400' : 'text-gray-400'
                      }`} />
                    </button>
                    <button
                      onClick={() => handleAttendanceChange(item.studentId, 1)}
                      className={`p-2 rounded-lg border-2 transition-colors ${
                        item.status === 1
                          ? 'border-red-500 bg-red-50 dark:bg-red-900/20'
                          : 'border-gray-300 dark:border-gray-600 hover:border-red-300'
                      }`}
                      title="Absent"
                    >
                      <XMarkIcon className={`w-5 h-5 ${
                        item.status === 1 ? 'text-red-600 dark:text-red-400' : 'text-gray-400'
                      }`} />
                    </button>
                  </div>

                  {/* Remarks */}
                  <input
                    type="text"
                    placeholder="Remarks (optional)"
                    value={item.remarks}
                    onChange={(e) => handleRemarksChange(item.studentId, e.target.value)}
                    className="input w-48 text-sm"
                  />

                  {/* Status Badge */}
                  <span className={`px-3 py-1 text-xs font-medium rounded-full ${
                    item.status === 0
                      ? 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-300'
                      : 'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-300'
                  }`}>
                    {item.status === 0 ? 'Present' : 'Absent'}
                  </span>
                </div>
              </div>
            ))}
          </div>

          {/* Submit Button */}
          <div className="mt-6 flex justify-end">
            <button
              onClick={handleSubmit}
              disabled={loading}
              className="btn btn-primary flex items-center"
            >
              {loading ? (
                <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white mr-2"></div>
              ) : null}
              {loading ? 'Saving...' : 'Save Attendance'}
            </button>
          </div>
        </div>
      )}

      {/* No Class Selected */}
      {!selectedClass && (
        <div className="card p-12 text-center">
          <CalendarIcon className="w-12 h-12 text-gray-400 mx-auto mb-4" />
          <h3 className="text-lg font-medium text-gray-900 dark:text-white mb-2">
            Select a Class
          </h3>
          <p className="text-gray-500 dark:text-gray-400">
            Choose a class from the dropdown above to start marking attendance.
          </p>
        </div>
      )}

      {/* No Students */}
      {selectedClass && students.length === 0 && (
        <div className="card p-12 text-center">
          <UsersIcon className="w-12 h-12 text-gray-400 mx-auto mb-4" />
          <h3 className="text-lg font-medium text-gray-900 dark:text-white mb-2">
            No Students Found
          </h3>
          <p className="text-gray-500 dark:text-gray-400">
            There are no students enrolled in this class.
          </p>
        </div>
      )}
    </div>
  );
};

export default AttendancePage;
