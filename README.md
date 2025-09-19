# Dify Java Sample

このリポジトリには、Maven でビルドできるシンプルな Java アプリケーションのサンプルが含まれています。

## 必要条件

- Java 17 以上
- Apache Maven 3.9 以上

## ビルドとテスト

```bash
mvn clean package
```

コマンドを実行すると、単体テストが実行され、`target/dify-sample-1.0.0-SNAPSHOT.jar` が生成されます。

## 実行方法

```bash
java -jar target/dify-sample-1.0.0-SNAPSHOT.jar
```

名前を指定して挨拶を表示したい場合は、コマンドライン引数を渡してください。

```bash
java -jar target/dify-sample-1.0.0-SNAPSHOT.jar Dify
```
