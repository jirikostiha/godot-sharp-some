# Conventions

## Versioning

Using [Semantic Versioning](https://semver.org/).

## Commits

Every commit to main branch follows [Conventional Commits](https://www.conventionalcommits.org/) conventions.

## Folder structure

* src - source code
  * code - source code of the libraries
  * quality - source code of tests and benchmarks
  * usage - source code of examples, a folder per library
* docs - documentation
* skills - agent skill for using the library
* cmd - auxiliary scripts
* .github - configuration of workflow actions
  * workflows - definition of workflows
* artf (generated) - assemblies or binaries
* TestResults (generated) - test results
* BenchmarkDotNet.Artifacts (generated, in the benchmarks project) - benchmarks results
