import importlib.util
import pathlib
import subprocess
import tempfile
import unittest
from unittest.mock import Mock, call


SCRIPT = pathlib.Path(__file__).with_name("ios-smoke.py")
SPEC = importlib.util.spec_from_file_location("ios_smoke", SCRIPT)
IOS_SMOKE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(IOS_SMOKE)


class AppContainerTests(unittest.TestCase):
    def test_accepts_existing_absolute_directory(self):
        with tempfile.TemporaryDirectory() as directory:
            query = Mock(return_value=directory)
            sleep = Mock()

            result = IOS_SMOKE.app_container("simulator", "bundle", query=query, sleep=sleep)

        self.assertEqual(result, pathlib.Path(directory))
        query.assert_called_once_with("get_app_container", "simulator", "bundle", "data", timeout=30)
        sleep.assert_not_called()

    def test_recovers_after_one_timeout(self):
        with tempfile.TemporaryDirectory() as directory:
            query = Mock(side_effect=[subprocess.TimeoutExpired(["simctl"], 30), directory])
            sleep = Mock()

            result = IOS_SMOKE.app_container("simulator", "bundle", query=query, sleep=sleep)

        self.assertEqual(result, pathlib.Path(directory))
        self.assertEqual(query.call_count, 2)
        sleep.assert_called_once_with(2)

    def test_recovers_after_two_timeouts(self):
        with tempfile.TemporaryDirectory() as directory:
            query = Mock(side_effect=[
                subprocess.TimeoutExpired(["simctl"], 30),
                subprocess.TimeoutExpired(["simctl"], 30),
                directory,
            ])
            sleep = Mock()

            result = IOS_SMOKE.app_container("simulator", "bundle", query=query, sleep=sleep)

        self.assertEqual(result, pathlib.Path(directory))
        self.assertEqual(query.call_count, 3)
        self.assertEqual(sleep.call_args_list, [call(2), call(2)])

    def test_timeout_exhaustion_raises_after_three_attempts(self):
        timeout = subprocess.TimeoutExpired(["simctl"], 30)
        query = Mock(side_effect=timeout)
        sleep = Mock()

        with self.assertRaises(subprocess.TimeoutExpired):
            IOS_SMOKE.app_container("simulator", "bundle", query=query, sleep=sleep)

        self.assertEqual(query.call_count, 3)
        self.assertEqual(sleep.call_args_list, [call(2), call(2)])

    def test_rejects_empty_relative_missing_and_file_paths_without_retry(self):
        with tempfile.TemporaryDirectory() as directory:
            file_path = pathlib.Path(directory) / "not-a-directory"
            file_path.write_text("file")
            invalid = ["", "relative/container", str(pathlib.Path(directory) / "missing"), str(file_path)]
            for value in invalid:
                with self.subTest(value=value):
                    query = Mock(return_value=value)
                    sleep = Mock()
                    with self.assertRaisesRegex(RuntimeError, "Invalid simulator data container"):
                        IOS_SMOKE.app_container("simulator", "bundle", query=query, sleep=sleep)
                    query.assert_called_once()
                    sleep.assert_not_called()

    def test_does_not_retry_definitive_command_errors(self):
        error = subprocess.CalledProcessError(1, ["simctl"], output="No app installed")
        query = Mock(side_effect=error)
        sleep = Mock()

        with self.assertRaises(subprocess.CalledProcessError):
            IOS_SMOKE.app_container("simulator", "bundle", query=query, sleep=sleep)

        query.assert_called_once()
        sleep.assert_not_called()


if __name__ == "__main__":
    unittest.main()
