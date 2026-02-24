namespace WebApp
{
    using Gulp;
    using Gulp.Lint;
    using Gulp.Test;
    using Gulp.Serve;
    using System;

    public class Gulpfile
    {
        public static void Main(string[] args)
        {
            Task.Run(() => Lint());
            Task.Run(() => Test());
            Task.Run(() => Serve());
        }

        public static void Lint()
        {
            Gulp.Task("lint", () =>
            {
                return Gulp.src("src/**/*.js")
                    .Pipe(Lint())
                    .Pipe(Lint.format())
                    .Pipe(Lint.failAfterError());
            });
        }

        public static void Test()
        {
            Gulp.Task("test", () =>
            {
                return Gulp.src("test/**/*.spec.js")
                    .Pipe(Test());
            });
        }

        public static void Serve()
        {
            Gulp.Task("serve", () =>
            {
                Gulp.watch("src/**/*", Gulp.series("lint", "test"));
                return Gulp.src("dist")
                    .Pipe(Serve(new ServeOptions
                    {
                        Port = 8080,
                        Open = true
                    }));
            });
        }
    }
}