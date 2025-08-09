import { useState, useEffect } from 'react';
import { 
  UsersIcon, 
  AcademicCapIcon, 
  UserGroupIcon, 
  ClipboardDocumentListIcon,
  ChartBarIcon,
  TrendingUpIcon,
  TrendingDownIcon
} from '@heroicons/react/24/outline';
import { dashboardAPI } from '../services/api';

const DashboardPage = () => {
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    fetchDashboardStats();
  }, []);

  const fetchDashboardStats = async () => {
    try {
      setLoading(true);
      const response = await dashboardAPI.getStats();
      setStats(response.data);
    } catch (err) {
      setError('Failed to load dashboard statistics');
      console.error('Dashboard stats error:', err);
    } finally {
      setLoading(false);
    }
  };

  const StatCard = ({ title, value, icon: Icon, change, changeType }) => (
    <div className="card p-6">
      <div className="flex items-center">
        <div className="flex-shrink-0">
          <div className="w-8 h-8 bg-primary-100 dark:bg-primary-900 rounded-lg flex items-center justify-center">
            <Icon className="w-5 h-5 text-primary-600 dark:text-primary-400" />
          </div>
        </div>
        <div className="ml-4 flex-1">
          <p className="text-sm font-medium text-gray-500 dark:text-gray-400">{title}</p>
          <p className="text-2xl font-semibold text-gray-900 dark:text-white">{value}</p>
          {change && (
            <div className="flex items-center mt-1">
              {changeType === 'up' ? (
                <TrendingUpIcon className="w-4 h-4 text-green-500" />
              ) : (
                <TrendingDownIcon className="w-4 h-4 text-red-500" />
              )}
              <span className={`ml-1 text-sm ${
                changeType === 'up' ? 'text-green-600 dark:text-green-400' : 'text-red-600 dark:text-red-400'
              }`}>
                {change}
              </span>
            </div>
          )}
        </div>
      </div>
    </div>
  );

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="text-center py-12">
        <p className="text-red-600 dark:text-red-400">{error}</p>
        <button 
          onClick={fetchDashboardStats}
          className="btn btn-primary mt-4"
        >
          Retry
        </button>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-gray-900 dark:text-white">Dashboard</h1>
        <p className="text-gray-600 dark:text-gray-400">Overview of your school management system</p>
      </div>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <StatCard
          title="Total Students"
          value={stats?.totalStudents || 0}
          icon={UsersIcon}
          change="+12%"
          changeType="up"
        />
        <StatCard
          title="Total Teachers"
          value={stats?.totalTeachers || 0}
          icon={AcademicCapIcon}
          change="+5%"
          changeType="up"
        />
        <StatCard
          title="Total Classes"
          value={stats?.totalClasses || 0}
          icon={UserGroupIcon}
          change="+2%"
          changeType="up"
        />
        <StatCard
          title="Attendance Rate"
          value={`${stats?.averageAttendancePercentage || 0}%`}
          icon={ClipboardDocumentListIcon}
          change="+3%"
          changeType="up"
        />
      </div>

      {/* Recent Activity */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Top Classes */}
        <div className="card p-6">
          <h3 className="text-lg font-semibold text-gray-900 dark:text-white mb-4">
            Top Classes by Student Count
          </h3>
          <div className="space-y-3">
            {stats?.topClasses?.map((classItem, index) => (
              <div key={classItem.id} className="flex items-center justify-between">
                <div className="flex items-center">
                  <span className="w-6 h-6 bg-primary-100 dark:bg-primary-900 text-primary-600 dark:text-primary-400 rounded-full flex items-center justify-center text-xs font-medium">
                    {index + 1}
                  </span>
                  <span className="ml-3 text-sm font-medium text-gray-900 dark:text-white">
                    {classItem.name} ({classItem.section})
                  </span>
                </div>
                <span className="text-sm text-gray-500 dark:text-gray-400">
                  {classItem.studentCount} students
                </span>
              </div>
            ))}
          </div>
        </div>

        {/* Top Teachers */}
        <div className="card p-6">
          <h3 className="text-lg font-semibold text-gray-900 dark:text-white mb-4">
            Top Teachers by Class Count
          </h3>
          <div className="space-y-3">
            {stats?.topTeachers?.map((teacher, index) => (
              <div key={teacher.id} className="flex items-center justify-between">
                <div className="flex items-center">
                  <span className="w-6 h-6 bg-primary-100 dark:bg-primary-900 text-primary-600 dark:text-primary-400 rounded-full flex items-center justify-center text-xs font-medium">
                    {index + 1}
                  </span>
                  <div className="ml-3">
                    <span className="text-sm font-medium text-gray-900 dark:text-white">
                      {teacher.name}
                    </span>
                    <p className="text-xs text-gray-500 dark:text-gray-400">
                      {teacher.subject}
                    </p>
                  </div>
                </div>
                <span className="text-sm text-gray-500 dark:text-gray-400">
                  {teacher.classCount} classes
                </span>
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* Quick Actions */}
      <div className="card p-6">
        <h3 className="text-lg font-semibold text-gray-900 dark:text-white mb-4">
          Quick Actions
        </h3>
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <button className="btn btn-primary flex items-center justify-center">
            <ClipboardDocumentListIcon className="w-5 h-5 mr-2" />
            Mark Attendance
          </button>
          <button className="btn btn-secondary flex items-center justify-center">
            <UsersIcon className="w-5 h-5 mr-2" />
            Add Student
          </button>
          <button className="btn btn-secondary flex items-center justify-center">
            <AcademicCapIcon className="w-5 h-5 mr-2" />
            Add Teacher
          </button>
        </div>
      </div>
    </div>
  );
};

export default DashboardPage;
